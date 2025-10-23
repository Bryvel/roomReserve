namespace roomReserve.Models;
using System;

public class Reservation
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string RoomId { get; set; }
    public DateTime Fecha { get; set; }
    public DateTime Horainicio { get; set;}
    public DateTime HoraFin { get; set; }


}
