import SwiftUI

struct ContentView: View {
    @StateObject private var locationManager = LocationManager()

    var body: some View {
        VStack(spacing: 20) {
            Image(systemName: "figure.run")
                .font(.system(size: 64))
                .foregroundColor(.blue)

            Text("MarathonTracker Pro iOS")
                .font(.title)
                .bold()

            if let location = locationManager.lastLocation {
                VStack(spacing: 8) {
                    Text("Latitud: \(location.coordinate.latitude, specifier: "%.6f")")
                    Text("Longitud: \(location.coordinate.longitude, specifier: "%.6f")")
                }
                .font(.subheadline)
                .foregroundColor(.secondary)
            } else {
                Text("Obteniendo señal GPS...")
                    .foregroundColor(.gray)
            }

            Button(action: {
                if locationManager.isTracking {
                    locationManager.stopTracking()
                } else {
                    locationManager.startTracking()
                }
            }) {
                Text(locationManager.isTracking ? "Detener Transmisión" : "Iniciar Tracking en Vivo")
                    .font(.headline)
                    .foregroundColor(.white)
                    .padding()
                    .frame(maxWidth: .infinity)
                    .background(locationManager.isTracking ? Color.red : Color.blue)
                    .cornerRadius(12)
            }
            .padding(.horizontal, 40)
        }
        .padding()
    }
}
