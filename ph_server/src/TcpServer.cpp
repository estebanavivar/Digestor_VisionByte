#include "../include/TcpServer.h"
#include <iostream>
#include <ws2tcpip.h>
#include <thread>
#include "../include/PortavoSensor.h"
#include <iomanip>
#include <sstream>
#include <cmath>
#include <unordered_map>
#include "../include/json.hpp"


using json = nlohmann::json; // Alias para la biblioteca JSON

static float round2(float value) {
    return std::round(value * 100.0f) / 100.0f;
}

TcpServer::TcpServer(const char* ip, int port)
    : ip_(ip), port_(port), running_(false), serverSocket_(INVALID_SOCKET) {}

TcpServer::~TcpServer() {
    stop();
}

void TcpServer::start() {
    WSADATA wsaData;
    if (WSAStartup(MAKEWORD(2, 2), &wsaData) != 0) {
        std::cerr << "Error al inicializar Winsock." << std::endl;
        return;
    }

    serverSocket_ = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (serverSocket_ == INVALID_SOCKET) {
        std::cerr << "Error al crear el socket." << std::endl;
        WSACleanup();
        return;
    }

    sockaddr_in server_addr{};
    server_addr.sin_family = AF_INET;
    if (inet_pton(AF_INET, ip_, &server_addr.sin_addr) != 1) {
        std::cerr << "Error al convertir la dirección IP." << std::endl;
        closesocket(serverSocket_);
        WSACleanup();
        return;
    }
    server_addr.sin_port = htons(port_);

    if (bind(serverSocket_, (sockaddr*)&server_addr, sizeof(server_addr)) == SOCKET_ERROR) {
        std::cerr << "Error en bind()." << std::endl;
        closesocket(serverSocket_);
        WSACleanup();
        return;
    }

    if (listen(serverSocket_, SOMAXCONN) == SOCKET_ERROR) {
        std::cerr << "Error en listen()." << std::endl;
        closesocket(serverSocket_);
        WSACleanup();
        return;
    }

    running_ = true;
    std::cout << "Servidor TCP/IP escuchando en el puerto " << port_ << "..." << std::endl;
    acceptClients();
}

void TcpServer::stop() {
    running_ = false;
    if (serverSocket_ != INVALID_SOCKET) {
        closesocket(serverSocket_);
        serverSocket_ = INVALID_SOCKET;
    }
    WSACleanup();
    std::cout << "Servidor cerrado correctamente." << std::endl;
}

void TcpServer::acceptClients() {
    while (running_) {
        std::cout << "Esperando conexion de un cliente..." << std::endl;

        fd_set readfds;
        FD_ZERO(&readfds);
        FD_SET(serverSocket_, &readfds);

        timeval timeout;
        timeout.tv_sec = 1;   // 1 segundo
        timeout.tv_usec = 0;

        int activity = select(0, &readfds, nullptr, nullptr, &timeout);

        if (!running_) break; // Permite salir rápidamente si se solicita el cierre

        if (activity < 0) {
            std::cerr << "Error en select(): " << WSAGetLastError() << std::endl;
            std::this_thread::sleep_for(std::chrono::milliseconds(100));
            continue;
        }

        if (activity == 0) {
            // Timeout: no hay conexiones, simplemente continúa el bucle
            continue;
        }

        if (FD_ISSET(serverSocket_, &readfds)) {
            SOCKET clientSocket = accept(serverSocket_, nullptr, nullptr);
            if (clientSocket == INVALID_SOCKET) {
                if (!running_) break;
                std::cerr << "Error en accept(): " << WSAGetLastError() << ". Intentando de nuevo..." << std::endl;
                std::this_thread::sleep_for(std::chrono::milliseconds(100));
                continue;
            }
            std::cout << "Cliente conectado." << std::endl;
            handleClient(clientSocket);
            std::cout << "Cliente desconectado. Esperando nuevo cliente..." << std::endl;
        }
    }
}

bool TcpServer::isShutdownRequested() const {
    return !running_;
}

void TcpServer::handleClient(SOCKET clientSocket) {
    char buffer[TCP_SERVER_BUFFER_SIZE];
    int bytes_received;
    while (running_) {
        bytes_received = recv(clientSocket, buffer, sizeof(buffer), 0);
        if (bytes_received > 0) {
            std::string msg(buffer, bytes_received);
            std::cout << "Recibido: " << msg << std::endl;

            if (msg == "read_all") {
                json j = readAllSensors();
                std::string respStr = j.dump();
				try
				{
					send(clientSocket, respStr.c_str(), static_cast<int>(respStr.size()), 0);
					continue;
				}
				catch (const std::exception&)
				{
					std::cerr << "Error al enviar datos al cliente." << std::endl;
					break;
				}
                
            }
            else if (msg == "close") {
                std::cout << "Cliente solicito cierre de conexion." << std::endl;
                break;
            }
            else if (msg == "shutdown") {
                std::cout << "Cliente solicito cierre de servidor." << std::endl;
                running_ = false;
                closesocket(serverSocket_);
                serverSocket_ = INVALID_SOCKET;
                break;
            }
			else
			{
				std::cout << "msg no aceptado:" << msg << std::endl;
			}
        } else if (bytes_received == 0) {
            std::cout << "Cliente cerro la conexión." << std::endl;
            break;
        } else {
            std::cerr << "Error en recv(): " << WSAGetLastError() << std::endl;
            break;
        }
    }
    closesocket(clientSocket);
}

json TcpServer::readAllSensors() {
    json j;
    try {
        auto sensors = PortavoSensor::readAllConnectedDevices();
        if (sensors.empty()) {
            j["message"] = "empty"; // vacío si no hay sensores
        } else {
            for (const auto& s : sensors) {
                float pH = round2(s.pH);
                float temp = round2(s.temperatureC);
                j[s.serial] = { {"temp", temp}, {"ph", pH} };
            }
            j["message"] = "OK"; // todo correcto
        }
    } catch (const std::exception& ex) {
        std::cerr << "Error leyendo sensores: " << ex.what() << std::endl;
        j["message"] = "error";
        j["error"] = ex.what();
    }
    return j;
}
