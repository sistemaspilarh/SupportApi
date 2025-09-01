using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Mensajerium
{
    public string Codigo { get; set; } = null!;

    public string Plantilla { get; set; } = null!;

    public string NombreSp { get; set; } = null!;

    public int IdSp { get; set; }

    public bool Esautomatico { get; set; }
}
