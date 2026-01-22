#define no_init_all

#include "../include/TcpServer.h"
#include <iostream>
#include <ws2tcpip.h>
#include <signal.h>
#include <thread>
#pragma comment(lib, "ws2_32.lib")

BOOL WINAPI console_handler(DWORD signal) {
    return TRUE;
}

int main() {
    if (!SetConsoleCtrlHandler(console_handler, TRUE)) {
        std::cerr << "No se pudo establecer el manejador de consola." << std::endl;
        return 1;
    }

    while (true) {
        TcpServer server("127.0.0.1", 8088);
        server.start();

        if (server.isShutdownRequested()) {
            std::cout << "Servidor cerrado por comando shutdown." << std::endl;
            break;
        } else {
            std::cerr << "Servidor detenido inesperadamente. Reiniciando en 2 segundos..." << std::endl;
            std::this_thread::sleep_for(std::chrono::seconds(2));
        }
    }
    return 0;
}
