package com.marathontracker

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp

class MainActivity : ComponentActivity() {
    private val webSocketManager = WebSocketManager("ws://10.0.2.2:3000") // 10.0.2.2 para Android Emulator a localhost

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            MaterialTheme {
                Surface(
                    modifier = Modifier.fillMaxSize(),
                    color = MaterialTheme.colorScheme.background
                ) {
                    TrackingScreen(webSocketManager)
                }
            }
        }
    }

    override fun onDestroy() {
        super.onDestroy()
        webSocketManager.disconnect()
    }
}

@Composable
fun TrackingScreen(webSocketManager: WebSocketManager) {
    var isTracking by remember { mutableStateOf(false) }
    var statusText by remember { mutableStateOf("Desconectado") }

    Column(
        modifier = Modifier
            .fillMaxSize()
            .padding(24.dp),
        horizontalAlignment = Alignment.CenterHorizontally,
        verticalArrangement = Arrangement.Center
    ) {
        Text(
            text = "🏃 MarathonTracker Pro",
            style = MaterialTheme.typography.headlineMedium
        )

        Spacer(modifier = Modifier.height(16.dp))

        Text(text = "Estado de Transmisión: $statusText")

        Spacer(modifier = Modifier.height(32.dp))

        Button(
            onClick = {
                if (!isTracking) {
                    webSocketManager.connect(
                        onOpen = { statusText = "Conectado al Servidor" },
                        onMessage = { msg -> statusText = "Recibido: $msg" },
                        onFailure = { t -> statusText = "Error: ${t.message}" }
                    )
                    isTracking = true
                } else {
                    webSocketManager.disconnect()
                    isTracking = false
                    statusText = "Desconectado"
                }
            }
        ) {
            Text(text = if (isTracking) "Detener Tracking" else "Iniciar Tracking en Vivo")
        }
    }
}
