import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom, Observable } from 'rxjs';
import { Booking, BookingApi, Room } from './booking-api';

function shiftDay(date: string, days: number) {
  const value = new Date(date + 'T00:00:00Z');
  value.setUTCDate(value.getUTCDate() + days);
  return value.toISOString().slice(0, 10);
}

function message(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 409)
      return 'This room is already booked for that time. Choose a different slot.';
    if (error.status === 400 || error.status === 404)
      return error.error?.detail || 'Check the room, date and meeting details.';
  }
  return 'Could not reach the booking service. Please try again.';
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './app.html',
})
export class App {
  private readonly api = inject(BookingApi);
  private readonly fb = inject(FormBuilder).nonNullable;
  readonly rooms = signal<Room[]>([]);
  readonly bookings = signal<Booking[]>([]);
  readonly room = signal<Room | undefined>(undefined);
  readonly date = signal(new Date().toISOString().slice(0, 10));
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly loadError = signal('');
  readonly error = signal('');
  readonly notice = signal('');
  readonly confirming = signal<number | null>(null);

  readonly form = this.fb.group(
    {
      title: ['', [Validators.required, Validators.maxLength(200), Validators.pattern(/\S/)]],
      start: ['09:00', Validators.required],
      end: ['10:00', Validators.required],
      overnight: false,
    },
    {
      validators: (group) => {
        const { start, end, overnight } = group.value;
        return !overnight && end <= start ? { interval: true } : null;
      },
    },
  );

  constructor() {
    void this.load();
  }

  async load() {
    this.loading.set(true);
    this.loadError.set('');
    this.confirming.set(null);
    this.bookings.set([]);
    try {
      if (!this.room()) {
        const rooms = await firstValueFrom(this.api.rooms());
        this.rooms.set(rooms);
        this.room.set(rooms[0]);
      }
      const room = this.room();
      if (room) this.bookings.set(await firstValueFrom(this.api.schedule(room.id, this.date())));
    } catch (err) {
      this.loadError.set(message(err));
    } finally {
      this.loading.set(false);
    }
  }

  select(room: Room | undefined, date: string) {
    if (!room || !/^\d{4}-\d{2}-\d{2}$/.test(date) || date.startsWith('0000')) return;
    this.room.set(room);
    this.date.set(date);
    this.error.set('');
    this.notice.set('');
    void this.load();
  }

  changeDate(input: HTMLInputElement) {
    if (input.validity.valid && input.value) this.select(this.room(), input.value);
    else input.value = this.date();
  }

  today() {
    this.select(this.room(), new Date().toISOString().slice(0, 10));
  }

  move(days: number) {
    this.select(this.room(), shiftDay(this.date(), days));
  }

  create() {
    const room = this.room();
    this.form.markAllAsTouched();
    if (!room || this.form.invalid || this.loading() || this.saving()) return;
    const { title, start, end, overnight } = this.form.getRawValue();
    const date = this.date();
    if (overnight && date === '9999-12-31') {
      this.error.set('Choose an earlier date for an overnight meeting.');
      return;
    }
    void this.save(
      this.api.create({
        roomId: room.id,
        title: title.trim(),
        startTimeUtc: date + 'T' + start + ':00Z',
        endTimeUtc: (overnight ? shiftDay(date, 1) : date) + 'T' + end + ':00Z',
      }),
      true,
    );
  }

  cancel(id: number) {
    void this.save(this.api.cancel(id), false);
  }

  private async save(operation: Observable<unknown>, creating: boolean) {
    if (this.saving()) return;
    this.saving.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      await firstValueFrom(operation);
      if (creating) this.form.reset();
      this.notice.set(creating ? 'Meeting booked.' : 'Booking cancelled.');
    } catch (err) {
      this.error.set(message(err));
    } finally {
      this.saving.set(false);
      await this.load();
    }
  }
}
