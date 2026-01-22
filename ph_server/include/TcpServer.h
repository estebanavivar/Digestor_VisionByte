#pragma once
#include <winsock2.h>
#include <unordered_map>
#include <string>
#include "json.hpp"

using json = nlohmann::json;

// Tamaño del buffer para la comunicación TCP
constexpr int TCP_SERVER_BUFFER_SIZE = 1024;

/**
 * @brief Servidor TCP síncrono que acepta un solo cliente a la vez.
 *        Tras la desconexión del cliente, vuelve a esperar una nueva conexión.
 */
class TcpServer {
public:
    /**
     * @brief Constructor del servidor.
     * @param ip Dirección IP en la que escuchar.
     * @param port Puerto en el que escuchar.
     */
    TcpServer(const char* ip, int port);
    ~TcpServer();

    /**
     * @brief Inicia el servidor y comienza a aceptar clientes.
     */
    void start();

    /**
     * @brief Detiene el servidor y libera los recursos.
     */
    void stop();

    /**
     * @brief Indica si se ha solicitado el apagado del servidor.
     * @return true si el servidor debe apagarse.
     */
    bool isShutdownRequested() const;

private:
    void acceptClients();
    void handleClient(SOCKET clientSocket);
    json readAllSensors();

    const char* ip_;
    int port_;
    bool running_;
    SOCKET serverSocket_;
};