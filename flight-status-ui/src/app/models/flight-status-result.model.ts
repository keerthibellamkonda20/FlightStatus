export type UnifiedStatus = 'OnTime' | 'Delayed' | 'Cancelled' | 'Diverted' | 'Unknown';

export interface FlightStatusResult {
  flightNumber: string;
  date: string;
  status: UnifiedStatus;
  provider: string;
  scheduledDepartureUtc?: string | null;
  actualDepartureUtc?: string | null;
  scheduledArrivalUtc?: string | null;
  actualArrivalUtc?: string | null;
  terminal?: string | null;
  gate?: string | null;
  delayReason?: string | null;
  lastUpdatedUtc?: string | null;
  message: string;
}
