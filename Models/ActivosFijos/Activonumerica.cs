using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Activonumerica
{
    public int Secuencial { get; set; }

    public int Secuencialactivo { get; set; }

    public string Codigocaracteristica { get; set; } = null!;

    public int Valorentero { get; set; }

    public int Valordecimal { get; set; }

    public bool Estaactivo { get; set; }

    public int Numeroverificador { get; set; }

    public virtual Caracteristica CodigocaracteristicaNavigation { get; set; } = null!;

    public virtual Activo SecuencialactivoNavigation { get; set; } = null!;
}
