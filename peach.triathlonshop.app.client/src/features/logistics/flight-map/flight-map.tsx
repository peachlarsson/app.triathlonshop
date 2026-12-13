import Map, { Layer, Marker, NavigationControl, Source } from "react-map-gl/maplibre";
import { Package } from "lucide-react";
import { setWorkerUrl } from "maplibre-gl";
import { useEffect } from "react";
import { toast } from "sonner";
import { useTheme } from "@/context/theme-provider";
import { WarehouseErrorPopup } from "../components/warehouse-error-popup";
import maplibreWorkerUrl from "maplibre-gl/dist/maplibre-gl-worker.mjs?worker&url";
import "maplibre-gl/dist/maplibre-gl.css";
import type { FlightRouteDto, WarehouseDto } from "../data/schema";

const lightMapStyle = "https://tiles.openfreemap.org/styles/positron";
const darkMapStyle = "https://tiles.openfreemap.org/styles/dark";

type FlightMapProps = {
  warehouses: WarehouseDto[];
  flightRoutes: FlightRouteDto[];
  error?: string;
  flightRoutesError?: string;
};

setWorkerUrl(maplibreWorkerUrl);

export function FlightMap({
  warehouses,
  flightRoutes,
  error,
  flightRoutesError,
}: FlightMapProps) {
  const { resolvedTheme } = useTheme();
  useEffect(() => {
    if (error) {
      toast.custom(
        (toastId) => (
          <WarehouseErrorPopup
            message={error}
            onDismiss={() => toast.dismiss(toastId)}
          />
        ),
        { id: "warehouse-location-error" },
      );
    }
  }, [error]);
  useEffect(() => {
    if (flightRoutesError) {
      toast.error("Could not load flight routes", {
        id: "flight-route-error",
        description: flightRoutesError,
      });
    }
  }, [flightRoutesError]);

  const warehouseMarkers = warehouses.flatMap((warehouse) => {
    const { latitude, longitude } = warehouse.location;
    if (
      typeof latitude !== "number" ||
      !Number.isFinite(latitude) ||
      typeof longitude !== "number" ||
      !Number.isFinite(longitude)
    ) {
      return [];
    }

    return [{ warehouse, latitude, longitude }];
  });

  const routeFeatures = flightRoutes.flatMap((flightRoute) => {
    const coordinates: [number, number][] = flightRoute.waypoints
      .slice()
      .sort(
        (first, second) =>
          Date.parse(first.timestamp) - Date.parse(second.timestamp),
      )
      .filter(
        ({ latitude, longitude }) =>
          Number.isFinite(latitude) && Number.isFinite(longitude),
      )
      .map(({ latitude, longitude }) => [longitude, latitude]);

    if (coordinates.length < 2) {
      return [];
    }

    return [
      {
        type: "Feature" as const,
        id: flightRoute.flightRouteId,
        properties: {},
        geometry: {
          type: "LineString" as const,
          coordinates,
        },
      },
    ];
  });

  return (
    <section
      aria-labelledby="flight-map-title"
      className="overflow-hidden rounded-xl border bg-card"
    >
      <div className="h-[420px] w-full">
        <Map
          aria-label="Map of Europe"
          initialViewState={{
            longitude: 15,
            latitude: 52,
            zoom: 3.2,
          }}
          mapStyle={resolvedTheme === "dark" ? darkMapStyle : lightMapStyle}
          minZoom={2}
          maxZoom={12}
        >
          <NavigationControl position="top-right" />
          <Source
            id="flight-routes"
            type="geojson"
            data={{
              type: "FeatureCollection",
              features: routeFeatures,
            }}
          >
            <Layer
              id="flight-route-lines"
              type="line"
              paint={{
                "line-color": resolvedTheme === "dark" ? "#60a5fa" : "#2563eb",
                "line-width": 3,
                "line-opacity": 0.85,
              }}
            />
          </Source>
          {warehouseMarkers.map(({ warehouse, latitude, longitude }) => (
            <Marker
              key={warehouse.warehouseId}
              longitude={longitude}
              latitude={latitude}
              anchor="center"
            >
              <div
                className="text-yellow-500 drop-shadow-md"
                title={warehouse.warehouseName}
              >
                <Package className="size-8 text-yellow-500" aria-hidden="true" />
              </div>
            </Marker>
          ))}
        </Map>
      </div>
    </section>
  );
}
