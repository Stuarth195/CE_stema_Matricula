namespace CS.Dominio;

public sealed class BloqueHorario
{
    public DiaSemana Dia { get; }
    public TimeOnly HoraInicio { get; }
    public TimeOnly HoraFin { get; }

    public BloqueHorario(DiaSemana dia, TimeOnly horaInicio, TimeOnly horaFin)
    {
        if (horaFin <= horaInicio)
            throw new ArgumentException("HoraFin debe ser mayor que HoraInicio.");
        Dia = dia;
        HoraInicio = horaInicio;
        HoraFin = horaFin;
    }

    public int DuracionMinutos => (int)(HoraFin - HoraInicio).TotalMinutes;

    public override string ToString() => $"{Dia} {HoraInicio:HH:mm}-{HoraFin:HH:mm}";
}
