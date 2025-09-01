using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class DivisionCodigordep
{
    public int Secuencialdivision { get; set; }

    public string Codigordep { get; set; } = null!;

    public bool Estaactivo { get; set; }

    public int Numeroverificador { get; set; }

    public virtual Division SecuencialdivisionNavigation { get; set; } = null!;
}
