#pragma once
#include <string>
#include <vector>
#include <stdexcept>
#include <windows.h>


class PortavoSensor {
public:
    // Represents one measurement set
    struct Measurement {
        std::string serial;
        float temperatureC;
        float pH;
    };

    // Constructor: represents one device
    explicit PortavoSensor(const std::string& serialNumber);

    // Disable copy, allow move
    PortavoSensor(const PortavoSensor&) = delete;
    PortavoSensor& operator=(const PortavoSensor&) = delete;
    PortavoSensor(PortavoSensor&&) noexcept = default;
    PortavoSensor& operator=(PortavoSensor&&) noexcept = default;

    ~PortavoSensor();

    // Core operations
    void connect();
    void disconnect();
    float readTemperatureCelsius();
    float readPHValue();

    const std::string& serialNumber() const { return serial_; }

    // ===== Static utility methods =====
    static void initializeDLL();
    static std::vector<std::string> listConnectedDevices();
    static std::vector<Measurement> readAllConnectedDevices();

private:
    // DLL handle (shared across instances)
    static HMODULE hDLL_;
    static bool dllLoaded_;

    unsigned char handle_ = 0;
    bool connected_ = false;
    std::string serial_;

    // DLL function pointers
    static void (*PortavoInitDll)();
    static unsigned long (*PortavoGetNumDevices)();
    static unsigned char (*PortavoGetSernoList)(unsigned char*);
    static unsigned char (*PortavoConnect)(unsigned char*);
    static unsigned char (*PortavoDisconnect)(unsigned char);
    static unsigned char (*PortavoReadWrite)(
        unsigned char handle, unsigned char slot, unsigned char index,
        unsigned char access, unsigned char* dataIn, unsigned short sizeIn,
        unsigned char* dataOut, unsigned short* sizeOut
    );

    float readValue(unsigned char slot, unsigned char index);
};
