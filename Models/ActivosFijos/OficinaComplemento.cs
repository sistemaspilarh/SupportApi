using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class OficinaComplemento
{
    public int Secuencialoficina { get; set; }

    public int Secuencialdivisionpolitica { get; set; }

    public bool Estaactivo { get; set; }

    public int Numeroverificador { get; set; }

    public string? Codigodepartamento { get; set; }

    public virtual Divisionpolitica SecuencialdivisionpoliticaNavigation { get; set; } = null!;

    public virtual Oficina SecuencialoficinaNavigation { get; set; } = null!;
}
