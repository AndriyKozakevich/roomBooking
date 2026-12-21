import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export interface Room {
  id: number;
  name: string;
}
export interface CreateBooking {
  roomId: number;
  title: string;
  startTimeUtc: string;
  endTimeUtc: string;
}
export interface Booking extends CreateBooking {
  id: number;
  status: 0 | 1;
}

@Injectable({ providedIn: 'root' })
export class BookingApi {
  private readonly http = inject(HttpClient);

  rooms() {
    return this.http.get<Room[]>('/api/rooms');
  }
  schedule(roomId: number, date: string) {
    return this.http.get<Booking[]>(`/api/rooms/${roomId}/bookings`, { params: { date } });
  }
  create(request: CreateBooking) {
    return this.http.post<Booking>('/api/bookings', request);
  }
  cancel(id: number) {
    return this.http.delete<void>(`/api/bookings/${id}`);
  }
}
