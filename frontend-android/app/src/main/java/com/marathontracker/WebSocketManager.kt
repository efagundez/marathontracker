package com.marathontracker

import okhttp3.*
import org.json.JSONObject

class WebSocketManager(private val serverUrl: String) {
    private var webSocket: WebSocket? = null
    private val client = OkHttpClient()

    fun connect(onOpen: () -> Unit, onMessage: (String) -> Unit, onFailure: (Throwable) -> Unit) {
        val request = Request.Builder().url(serverUrl).build()
        webSocket = client.newWebSocket(request, object : WebSocketListener() {
            override fun onOpen(webSocket: WebSocket, response: Response) {
                onOpen()
            }

            override fun onMessage(webSocket: WebSocket, text: String) {
                onMessage(text)
            }

            override fun onFailure(webSocket: WebSocket, t: Throwable, response: Response?) {
                onFailure(t)
            }
        })
    }

    fun sendLocationUpdate(runnerId: String, category: String, lat: Double, lon: Double) {
        val json = JSONObject().apply {
            put("runnerId", runnerId)
            put("category", category)
            put("lat", lat)
            put("lon", lon)
            put("timestamp", System.currentTimeMillis())
        }
        val socketPayload = JSONObject().apply {
            put("event", "location_update")
            put("data", json)
        }
        webSocket?.send(socketPayload.toString())
    }

    fun disconnect() {
        webSocket?.close(1000, "App closed")
    }
}
