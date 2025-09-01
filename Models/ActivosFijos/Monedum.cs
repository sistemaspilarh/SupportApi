using System;
using System.Collections.Generic;

namespace SupportApi.Models.ActivosFijos;

public partial class Monedum
{
    public int Secuencial { get; set; }

    public string Nombre { get; set; } = null!;

    public string Simbolo { get; set; } = null!;

    public bool Estaactiva { get; set; }

    public int Numeroverificador { get; set; }

    public string? Codigopais { get; set; }

    public virtual ICollection<Activo> Activos { get; set; } = new List<Activo>();

    public virtual Pai? CodigopaisNavigation { get; set; }

    public virtual ICollection<Empresa> Empresas { get; set; } = new List<Empresa>();

    public virtual ICollection<Indicecorreccion> Indicecorreccions { get; set; } = new List<Indicecorreccion>();
}
