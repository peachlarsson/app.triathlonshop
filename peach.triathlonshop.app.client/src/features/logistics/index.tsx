import { getRouteApi } from "@tanstack/react-router";
import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { type SortingState } from "@tanstack/react-table";
import { Header } from "@/components/layout/header";
import { Main } from "@/components/layout/main";
import { ThemeSwitch } from "@/components/theme-switch";
import { LogisticsHeader } from "./components/logistics-header";
import { LogisticsOrdersTable } from "./components/logistics-orders-table";
import { FlightMap } from "./flight-map/flight-map";
import { useLogisticsOrders } from "./hooks/use-logistics-orders";
import { fetchFlightRoutes, fetchWarehouses } from "./data/api";
import { OrderStatus, SortKey as SortKeyOrders } from "@/common/schemas/orders-request-dto";
import { SortDirection } from "@/common/schemas/sort";
import { ColumnId } from "./data/schema";

const route = getRouteApi("/logistics");

const orderStatuses = [OrderStatus.Confirmed, OrderStatus.Dispatched, OrderStatus.Shipped];

const toSortKey = (columnId?: string): SortKeyOrders => {
  if (columnId === ColumnId.OrderNumber) return SortKeyOrders.OrderNumber;
  if (columnId === ColumnId.TransportStatus) return SortKeyOrders.TransportStatus;
  if (columnId === ColumnId.EstimatedDeliveryDate) return SortKeyOrders.EstimatedDeliveryDate;
  if (columnId === ColumnId.PlacedAt) return SortKeyOrders.PlacedAt;
  return SortKeyOrders.PlacedAt;
};

export function Logistics() {
  const search = route.useSearch();
  const navigate = route.useNavigate();
  const [sorting, setSorting] = useState<SortingState>([
    { id: ColumnId.PlacedAt, desc: true },
  ]);
  const sort = sorting[0];
  const destinationLocation =
    typeof search.destinationLocation === "string"
      ? search.destinationLocation
      : "";
  const {
    data: warehouseResponse,
    error: warehousesError,
  } = useQuery({
    queryKey: ["logistics", "warehouses"],
    queryFn: ({ signal }) => fetchWarehouses(signal),
  });
  const {
    data: flightRouteResponse,
    error: flightRoutesError,
  } = useQuery({
    queryKey: ["logistics", "flight-routes"],
    queryFn: ({ signal }) => fetchFlightRoutes(signal),
  });
  const {
    data: orders,
    error,
    isPending,
  } = useLogisticsOrders(
    {
      orderStatuses,
      destinationLocation,
      pageNumber: search.page ?? 1,
      pageSize: search.pageSize ?? 10,
      sortKey: toSortKey(sort?.id),
      sortDirection: sort?.desc ? SortDirection.Desc : SortDirection.Asc,
    }
  );

  const totalCount = orders?.totalCount ?? 0;

  return (
    <>
      <Header>
        <div className="ms-auto">
          <ThemeSwitch />
        </div>
      </Header>
      <Main className="flex flex-1 flex-col gap-6">
        <LogisticsHeader
          totalOrders={totalCount}
          isLoading={isPending}
          hasError={Boolean(error)}
        />
        <FlightMap
          warehouses={warehouseResponse?.warehouses ?? []}
          flightRoutes={flightRouteResponse?.flightRoutes ?? []}
          error={
            warehousesError instanceof Error
              ? warehousesError.message
              : undefined
          }
          flightRoutesError={
            flightRoutesError instanceof Error
              ? flightRoutesError.message
              : undefined
          }
        />
        <LogisticsOrdersTable
          data={orders?.data ?? []}
          totalCount={totalCount}
          isLoading={isPending}
          error={error instanceof Error ? error.message : undefined}
          search={search}
          navigate={navigate}
          sorting={sorting}
          onSortingChange={setSorting}
          destinationLocation={destinationLocation}
        />
      </Main>
    </>
  );
}