using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Diferenciatabla
{
    public int Secuencial { get; set; }

    public string Tabla { get; set; } = null!;

    public int Registrodiferente { get; set; }

    public long? Tiempo { get; set; }
}
