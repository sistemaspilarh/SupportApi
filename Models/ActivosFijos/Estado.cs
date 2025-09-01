using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Estado
{
    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int Numeroverificador { get; set; }
}
