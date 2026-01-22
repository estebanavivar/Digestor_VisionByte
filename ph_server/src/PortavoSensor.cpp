#include "../include/PortavoSensor.h"
#include <iostream>
#include <cstring>
#include <filesystem>

HMODULE PortavoSensor::hDLL_ = nullptr;
bool PortavoSensor::dllLoaded_ = false;

// DLL function pointers
void (*PortavoSensor::PortavoInitDll)() = nullptr;
unsigned long (*PortavoSensor::PortavoGetNumDevices)() = nullptr;
unsigned char (*PortavoSensor::PortavoGetSernoList)(unsigned char*) = nullptr;
unsigned char (*PortavoSensor::PortavoConnect)(unsigned char*) = nullptr;
unsigned char (*PortavoSensor::PortavoDisconnect)(unsigned char) = nullptr;
unsigned char (*PortavoSensor::PortavoReadWrite)(
    unsigned char, unsigned char, unsigned char, unsigned char,
    unsigned char*, unsigned short, unsigned char*, unsigned short*
) = nullptr;

// ------------------ Initialization ---------------------
void PortavoSensor::initializeDLL() {
    if (dllLoaded_) return;

    char exePath[MAX_PATH];
    GetModuleFileNameA(nullptr, exePath, MAX_PATH);
    std::filesystem::path dllPath = std::filesystem::path(exePath).parent_path() / "portavo.dll";

    if (!std::filesystem::exists(dllPath)) {
        std::cerr << "La DLL no existe en la ruta: " << dllPath << std::endl;
        throw std::runtime_error("No se encontró portavo.dll");
    }

    hDLL_ = LoadLibraryA("portavo.dll");
    if (!hDLL_) {
        DWORD error = GetLastError();
        std::cerr << "Error al cargar DLL: " << error << " en " << dllPath << std::endl;
        throw std::runtime_error("Failed to load portavo.dll");
    }

    PortavoInitDll = (void (*)())GetProcAddress(hDLL_, "PortavoInitDll");
    PortavoGetNumDevices = (unsigned long (*)())GetProcAddress(hDLL_, "PortavoGetNumDevices");
    PortavoGetSernoList = (unsigned char (*)(unsigned char*))GetProcAddress(hDLL_, "PortavoGetSernoList");
    PortavoConnect = (unsigned char (*)(unsigned char*))GetProcAddress(hDLL_, "PortavoConnect");
    PortavoDisconnect = (unsigned char (*)(unsigned char))GetProcAddress(hDLL_, "PortavoDisconnect");
    PortavoReadWrite = (unsigned char (*)(
        unsigned char, unsigned char, unsigned char, unsigned char,
        unsigned char*, unsigned short, unsigned char*, unsigned short*
    ))GetProcAddress(hDLL_, "PortavoReadWrite");

    if (!PortavoInitDll || !PortavoGetNumDevices || !PortavoGetSernoList ||
        !PortavoConnect || !PortavoDisconnect || !PortavoReadWrite) {
        throw std::runtime_error("Failed to resolve Portavo DLL functions");
    }

    PortavoInitDll();
    dllLoaded_ = true;
}

// ------------------ Constructors / destructors ---------------------
PortavoSensor::PortavoSensor(const std::string& serialNumber)
    : serial_(serialNumber) {
    initializeDLL();
}

PortavoSensor::~PortavoSensor() {
    if (connected_) disconnect();
}

// ------------------ Connection Management ---------------------
void PortavoSensor::connect() {
    if (connected_) return;

    unsigned char serno[17];
    memset(serno, 0x20, 16);
    memcpy(serno, serial_.c_str(), std::min<size_t>(serial_.size(), 16));
    serno[16] = '\0';

    handle_ = PortavoConnect(serno);
    if (handle_ >= 100)
        throw std::runtime_error("Failed to connect to Portavo " + serial_);
    connected_ = true;
}

void PortavoSensor::disconnect() {
    if (connected_) {
        PortavoDisconnect(handle_);
        connected_ = false;
    }
}

// ------------------ Value Reading ---------------------
float PortavoSensor::readValue(unsigned char slot, unsigned char index) {
    unsigned char dataIn[256] = {0};
    unsigned char dataOut[256] = {0};
    unsigned short sizeOut = 0;

    unsigned char result = PortavoReadWrite(handle_, slot, index, 0, dataIn, 0, dataOut, &sizeOut);
    if (result != 0)
        throw std::runtime_error("Read error from Portavo device");

    struct t_dv {
        float value;
        unsigned char reserved;
        unsigned char decimalplace;
        unsigned short unit;
    };

    if (sizeOut < sizeof(t_dv))
        throw std::runtime_error("Unexpected data size");

    t_dv val;
    memcpy(&val, dataOut, sizeof(t_dv));
    return val.value;
}

float PortavoSensor::readTemperatureCelsius() {
    return readValue(5, 60);
}

float PortavoSensor::readPHValue() {
    return readValue(4, 84);
}

// ------------------ Static: List Devices ---------------------
std::vector<std::string> PortavoSensor::listConnectedDevices() {
    initializeDLL();

    unsigned char buffer[1700] = {0};  // space for up to 100 devices
    unsigned long bytes = PortavoGetSernoList(buffer);
    std::vector<std::string> devices;

    for (unsigned long offset = 0; offset < bytes; offset += 17) {
        std::string serial(reinterpret_cast<char*>(buffer + offset), 16);
        // Trim trailing spaces
        serial.erase(serial.find_last_not_of(' ') + 1);
        if (!serial.empty())
            devices.push_back(serial);
    }
    return devices;
}

// ------------------ Static: Read All ---------------------
std::vector<PortavoSensor::Measurement> PortavoSensor::readAllConnectedDevices() {
    std::vector<Measurement> results;
    auto devices = listConnectedDevices();

    for (const auto& serial : devices) {
        try {
            PortavoSensor sensor(serial);
            sensor.connect();
            Measurement m{serial, sensor.readTemperatureCelsius(), sensor.readPHValue()};
            results.push_back(m);
            sensor.disconnect();
        } catch (const std::exception& ex) {
            std::cerr << "Error with sensor " << serial << ": " << ex.what() << "\n";
        }
    }
    return results;
}
