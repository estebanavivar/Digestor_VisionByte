#include "PortavoSensor.h"
#include <iostream>

int main() {
    try {
        auto sensors = PortavoSensor::readAllConnectedDevices();
        if (sensors.empty()) {
            std::cout << "No Portavo sensors found.\n";
            return 0;
        }

        for (const auto& s : sensors) {
            std::cout << "Sensor [" << s.serial << "] -> "
                      << "Temp: " << s.temperatureC << " °C, "
                      << "pH: " << s.pH << std::endl;
        }

    } catch (const std::exception& ex) {
        std::cerr << "Error: " << ex.what() << std::endl;
    }
}
