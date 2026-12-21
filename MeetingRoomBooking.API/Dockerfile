FROM node:24-alpine AS ui
WORKDIR /ui
COPY meeting-room-booking-ui/package*.json ./
RUN npm ci
COPY meeting-room-booking-ui/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY MeetingRoomBooking.Domain/ MeetingRoomBooking.Domain/
COPY MeetingRoomBooking.Application/ MeetingRoomBooking.Application/
COPY MeetingRoomBooking.Infrastructure/ MeetingRoomBooking.Infrastructure/
COPY MeetingRoomBooking.API/ MeetingRoomBooking.API/
RUN dotnet publish MeetingRoomBooking.API/MeetingRoomBooking.API.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out/ ./
COPY --from=ui /ui/dist/meeting-room-booking-ui/browser/ wwwroot/
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "MeetingRoomBooking.API.dll"]
