using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SupportApi.Models.ActivosFijos;

public partial class ActivosFijosContext : DbContext
{
    public ActivosFijosContext()
    {
    }

    public ActivosFijosContext(DbContextOptions<ActivosFijosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accesorio> Accesorios { get; set; }

    public virtual DbSet<AccesorioBaja> AccesorioBajas { get; set; }

    public virtual DbSet<Actividadeconomica> Actividadeconomicas { get; set; }

    public virtual DbSet<Actividadeconomicacnb> Actividadeconomicacnbs { get; set; }

    public virtual DbSet<Activo> Activos { get; set; }

    public virtual DbSet<ActivoActivacion> ActivoActivacions { get; set; }

    public virtual DbSet<ActivoActivodiferido> ActivoActivodiferidos { get; set; }

    public virtual DbSet<ActivoArea> ActivoAreas { get; set; }

    public virtual DbSet<ActivoBaja> ActivoBajas { get; set; }

    public virtual DbSet<ActivoDepreciadototal> ActivoDepreciadototals { get; set; }

    public virtual DbSet<Activoadjunto> Activoadjuntos { get; set; }

    public virtual DbSet<Activobajalote> Activobajalotes { get; set; }

    public virtual DbSet<Activobooleana> Activobooleanas { get; set; }

    public virtual DbSet<Activocaracteristicalistum> Activocaracteristicalista { get; set; }

    public virtual DbSet<ActivoeventualGaranthipotecar> ActivoeventualGaranthipotecars { get; set; }

    public virtual DbSet<ActivoeventualGarantprendarium> ActivoeventualGarantprendaria { get; set; }

    public virtual DbSet<Activofecha> Activofechas { get; set; }

    public virtual DbSet<Activoinformacionanterior> Activoinformacionanteriors { get; set; }

    public virtual DbSet<Activomejora> Activomejoras { get; set; }

    public virtual DbSet<Activonumerica> Activonumericas { get; set; }

    public virtual DbSet<Activooficinaprorrateo> Activooficinaprorrateos { get; set; }

    public virtual DbSet<Activooficinaprorrateoarea> Activooficinaprorrateoareas { get; set; }

    public virtual DbSet<Activotexto> Activotextos { get; set; }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<Avaluo> Avaluos { get; set; }

    public virtual DbSet<Banco> Bancos { get; set; }

    public virtual DbSet<BancoFormatoestadoctaban> BancoFormatoestadoctabans { get; set; }

    public virtual DbSet<Bancoempresa> Bancoempresas { get; set; }

    public virtual DbSet<Calculo> Calculos { get; set; }

    public virtual DbSet<Calculooficina> Calculooficinas { get; set; }

    public virtual DbSet<Calculooficinacalculo> Calculooficinacalculos { get; set; }

    public virtual DbSet<Calendario> Calendarios { get; set; }

    public virtual DbSet<Calificacionriesgomicrofactoring> Calificacionriesgomicrofactorings { get; set; }

    public virtual DbSet<Campodireccion> Campodireccions { get; set; }

    public virtual DbSet<Campoparametro> Campoparametros { get; set; }

    public virtual DbSet<CampoparametroTexto> CampoparametroTextos { get; set; }

    public virtual DbSet<Campoparametrovalorlistum> Campoparametrovalorlista { get; set; }

    public virtual DbSet<Caracteristica> Caracteristicas { get; set; }

    public virtual DbSet<CaracteristicaBooleana> CaracteristicaBooleanas { get; set; }

    public virtual DbSet<CaracteristicaFecha> CaracteristicaFechas { get; set; }

    public virtual DbSet<CaracteristicaNumerica> CaracteristicaNumericas { get; set; }

    public virtual DbSet<CaracteristicaTexto> CaracteristicaTextos { get; set; }

    public virtual DbSet<Caracteristicalistamultiple> Caracteristicalistamultiples { get; set; }

    public virtual DbSet<Caracteristicalistum> Caracteristicalista { get; set; }

    public virtual DbSet<Caracteristicatipocaracterist> Caracteristicatipocaracterists { get; set; }

    public virtual DbSet<Codigopresupuestario> Codigopresupuestarios { get; set; }

    public virtual DbSet<CondicionCtacblevalorizacion> CondicionCtacblevalorizacions { get; set; }

    public virtual DbSet<CondicionCuentacontable> CondicionCuentacontables { get; set; }

    public virtual DbSet<Control> Controls { get; set; }

    public virtual DbSet<Controldetalle> Controldetalles { get; set; }

    public virtual DbSet<CostoActividadeconomicaDivisionpolitica> CostoActividadeconomicaDivisionpoliticas { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<Detallepresupuestoglobal> Detallepresupuestoglobals { get; set; }

    public virtual DbSet<Diferenciatabla> Diferenciatablas { get; set; }

    public virtual DbSet<Directivo> Directivos { get; set; }

    public virtual DbSet<Directivoparientevinculado> Directivoparientevinculados { get; set; }

    public virtual DbSet<Division> Divisions { get; set; }

    public virtual DbSet<DivisionActiecontipoindustrium> DivisionActiecontipoindustria { get; set; }

    public virtual DbSet<DivisionCodigordep> DivisionCodigordeps { get; set; }

    public virtual DbSet<DivisionEnlazaactiecon> DivisionEnlazaactiecons { get; set; }

    public virtual DbSet<Divisionbooleana> Divisionbooleanas { get; set; }

    public virtual DbSet<Divisioncaracteristicalistum> Divisioncaracteristicalista { get; set; }

    public virtual DbSet<DivisionestructuraactfijoCond> DivisionestructuraactfijoConds { get; set; }

    public virtual DbSet<Divisionfecha> Divisionfechas { get; set; }

    public virtual DbSet<Divisionnumerica> Divisionnumericas { get; set; }

    public virtual DbSet<Divisionpolitica> Divisionpoliticas { get; set; }

    public virtual DbSet<Divisiontexto> Divisiontextos { get; set; }

    public virtual DbSet<EmpParmejecucionactivosfijo> EmpParmejecucionactivosfijos { get; set; }

    public virtual DbSet<Empofiperfiscalgenactacomi> Empofiperfiscalgenactacomis { get; set; }

    public virtual DbSet<Empresa> Empresas { get; set; }

    public virtual DbSet<EmpresaClaveseguridad> EmpresaClaveseguridads { get; set; }

    public virtual DbSet<EmpresaDocumento> EmpresaDocumentos { get; set; }

    public virtual DbSet<EmpresaInformacioncontacto> EmpresaInformacioncontactos { get; set; }

    public virtual DbSet<EmpresaInformacionsri> EmpresaInformacionsris { get; set; }

    public virtual DbSet<EmpresaNumcertifireten> EmpresaNumcertifiretens { get; set; }

    public virtual DbSet<EmpresaParametrobusquedacli> EmpresaParametrobusquedaclis { get; set; }

    public virtual DbSet<EmpresaParametrodivisiongeo> EmpresaParametrodivisiongeos { get; set; }

    public virtual DbSet<EmpresaParametrolog> EmpresaParametrologs { get; set; }

    public virtual DbSet<EmpresaParametromensajerium> EmpresaParametromensajeria { get; set; }

    public virtual DbSet<EmpresaParametrooficonsoli> EmpresaParametrooficonsolis { get; set; }

    public virtual DbSet<EmpresaParametroplandecuenta> EmpresaParametroplandecuentas { get; set; }

    public virtual DbSet<EmpresaParametroporcentajeiva> EmpresaParametroporcentajeivas { get; set; }

    public virtual DbSet<EmpresaParametroreposentencium> EmpresaParametroreposentencia { get; set; }

    public virtual DbSet<EmpresaUsuariodocumento> EmpresaUsuariodocumentos { get; set; }

    public virtual DbSet<Empresaburocredito> Empresaburocreditos { get; set; }

    public virtual DbSet<Empresaimagenpersona> Empresaimagenpersonas { get; set; }

    public virtual DbSet<Empresatelefonica> Empresatelefonicas { get; set; }

    public virtual DbSet<Estado> Estados { get; set; }

    public virtual DbSet<Estadoactivo> Estadoactivos { get; set; }

    public virtual DbSet<Estadofisicoactivo> Estadofisicoactivos { get; set; }

    public virtual DbSet<EstructactfijcondCuentasorden> EstructactfijcondCuentasordens { get; set; }

    public virtual DbSet<Fondocnb> Fondocnbs { get; set; }

    public virtual DbSet<IdentificacionbancariaBanco> IdentificacionbancariaBancos { get; set; }

    public virtual DbSet<Impuestorentum> Impuestorenta { get; set; }

    public virtual DbSet<Indicecorreccion> Indicecorreccions { get; set; }

    public virtual DbSet<Institucionfinanciera> Institucionfinancieras { get; set; }

    public virtual DbSet<Mensaje> Mensajes { get; set; }

    public virtual DbSet<Mensajerium> Mensajeria { get; set; }

    public virtual DbSet<Monedum> Moneda { get; set; }

    public virtual DbSet<MotivoActivobaja> MotivoActivobajas { get; set; }

    public virtual DbSet<Motivobajdivestructuactfijcond> Motivobajdivestructuactfijconds { get; set; }

    public virtual DbSet<MovimientocontrolActivo> MovimientocontrolActivos { get; set; }

    public virtual DbSet<NivelCodigointerno> NivelCodigointernos { get; set; }

    public virtual DbSet<Niveldivision> Niveldivisions { get; set; }

    public virtual DbSet<Oficina> Oficinas { get; set; }

    public virtual DbSet<OficinaComplemento> OficinaComplementos { get; set; }

    public virtual DbSet<OficinaComplementosri> OficinaComplementosris { get; set; }

    public virtual DbSet<OficinaFirmante> OficinaFirmantes { get; set; }

    public virtual DbSet<OficinaGeolocalizacion> OficinaGeolocalizacions { get; set; }

    public virtual DbSet<Oficinaarea> Oficinaareas { get; set; }

    public virtual DbSet<Oficinadepartamento> Oficinadepartamentos { get; set; }

    public virtual DbSet<Oficinapdum> Oficinapda { get; set; }

    public virtual DbSet<Oficinapuntoventum> Oficinapuntoventa { get; set; }

    public virtual DbSet<Oficinazona> Oficinazonas { get; set; }

    public virtual DbSet<Padredivision> Padredivisions { get; set; }

    public virtual DbSet<Pai> Pais { get; set; }

    public virtual DbSet<Pdum> Pda { get; set; }

    public virtual DbSet<PersonaResponsable> PersonaResponsables { get; set; }

    public virtual DbSet<Plantillahtml> Plantillahtmls { get; set; }

    public virtual DbSet<Productomicrofactoring> Productomicrofactorings { get; set; }

    public virtual DbSet<PuntodeventaDepartamento> PuntodeventaDepartamentos { get; set; }

    public virtual DbSet<Semillaidentity> Semillaidentities { get; set; }

    public virtual DbSet<Serviciosinreplica> Serviciosinreplicas { get; set; }

    public virtual DbSet<Solicitudactivobaja> Solicitudactivobajas { get; set; }

    public virtual DbSet<SolicitudactivobajaCompcausal> SolicitudactivobajaCompcausals { get; set; }

    public virtual DbSet<Solicitudactivobajacambioest> Solicitudactivobajacambioests { get; set; }

    public virtual DbSet<Solicitudactivobajalote> Solicitudactivobajalotes { get; set; }

    public virtual DbSet<Storeprocedure> Storeprocedures { get; set; }

    public virtual DbSet<Tipoarea> Tipoareas { get; set; }

    public virtual DbSet<Tipobanco> Tipobancos { get; set; }

    public virtual DbSet<Tipocaracteristica> Tipocaracteristicas { get; set; }

    public virtual DbSet<Tipocorreo> Tipocorreos { get; set; }

    public virtual DbSet<Tipodivision> Tipodivisions { get; set; }

    public virtual DbSet<TipodivisionEmpresa> TipodivisionEmpresas { get; set; }

    public virtual DbSet<Tipogarantiacnb> Tipogarantiacnbs { get; set; }

    public virtual DbSet<Tipoindustrium> Tipoindustria { get; set; }

    public virtual DbSet<Tipotelefono> Tipotelefonos { get; set; }

    public virtual DbSet<Traslado> Traslados { get; set; }

    public virtual DbSet<Trasladodetalle> Trasladodetalles { get; set; }

    public virtual DbSet<Zona> Zonas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Accesorio>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("ACCESORIO_PK");

            entity.ToTable("ACCESORIO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => e.Secuencialactivo, "ACCESORIO_I01").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(400)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Marca)
                .HasMaxLength(100)
                .HasColumnName("MARCA");
            entity.Property(e => e.Modelo)
                .HasMaxLength(100)
                .HasColumnName("MODELO");
            entity.Property(e => e.Numeroserie)
                .HasMaxLength(100)
                .HasColumnName("NUMEROSERIE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Accesorios)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ACCESORIO_R01");
        });

        modelBuilder.Entity<AccesorioBaja>(entity =>
        {
            entity.HasKey(e => e.Secuencialaccesorio).HasName("ACCESORIO_BAJA_PK");

            entity.ToTable("ACCESORIO_BAJA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialaccesorio)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACCESORIO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Fechabaja)
                .HasColumnType("datetime")
                .HasColumnName("FECHABAJA");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Motivo)
                .HasMaxLength(300)
                .HasColumnName("MOTIVO");

            entity.HasOne(d => d.SecuencialaccesorioNavigation).WithOne(p => p.AccesorioBaja)
                .HasForeignKey<AccesorioBaja>(d => d.Secuencialaccesorio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ACCESORIO_BAJA_R01");
        });

        modelBuilder.Entity<Actividadeconomica>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision);

            entity.ToTable("ACTIVIDADECONOMICA", "FBS_GENERALES");

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Apnfd).HasColumnName("APNFD");
            entity.Property(e => e.Esproductiva).HasColumnName("ESPRODUCTIVA");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.Actividadeconomica)
                .HasForeignKey<Actividadeconomica>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVIDADECONOMICA_DIVISION");
        });

        modelBuilder.Entity<Actividadeconomicacnb>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision);

            entity.ToTable("ACTIVIDADECONOMICACNBS", "FBS_GENERALES");

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Activo>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("ACTIVO_PK");

            entity.ToTable("ACTIVO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialdivestructuraactfijo, e.Numerosecuencial }, "IX_ACTIVO").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocompuesto)
                .HasMaxLength(100)
                .HasColumnName("CODIGOCOMPUESTO");
            entity.Property(e => e.Codigoestadoactivo)
                .HasMaxLength(20)
                .HasColumnName("CODIGOESTADOACTIVO");
            entity.Property(e => e.Codigoestadofisicoactivo)
                .HasMaxLength(20)
                .HasColumnName("CODIGOESTADOFISICOACTIVO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Costo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("COSTO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Esactivodiferido).HasColumnName("ESACTIVODIFERIDO");
            entity.Property(e => e.Eseventual).HasColumnName("ESEVENTUAL");
            entity.Property(e => e.Fechaadquisicion)
                .HasColumnType("datetime")
                .HasColumnName("FECHAADQUISICION");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Numerosecuencial).HasColumnName("NUMEROSECUENCIAL");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivestructuraactfijo).HasColumnName("SECUENCIALDIVESTRUCTURAACTFIJO");
            entity.Property(e => e.Secuencialmoneda).HasColumnName("SECUENCIALMONEDA");
            entity.Property(e => e.Secuencialoficinadepartamento).HasColumnName("SECUENCIALOFICINADEPARTAMENTO");
            entity.Property(e => e.Secuencialpersonaresponsable).HasColumnName("SECUENCIALPERSONARESPONSABLE");

            entity.HasOne(d => d.CodigoestadoactivoNavigation).WithMany(p => p.Activos)
                .HasForeignKey(d => d.Codigoestadoactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ACTIVO_R04");

            entity.HasOne(d => d.CodigoestadofisicoactivoNavigation).WithMany(p => p.Activos)
                .HasForeignKey(d => d.Codigoestadofisicoactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_ESTADOFISICOACTIVO");

            entity.HasOne(d => d.SecuencialdivestructuraactfijoNavigation).WithMany(p => p.Activos)
                .HasForeignKey(d => d.Secuencialdivestructuraactfijo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_DIVISION");

            entity.HasOne(d => d.SecuencialmonedaNavigation).WithMany(p => p.Activos)
                .HasForeignKey(d => d.Secuencialmoneda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_MONEDA");

            entity.HasOne(d => d.SecuencialoficinadepartamentoNavigation).WithMany(p => p.Activos)
                .HasForeignKey(d => d.Secuencialoficinadepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_OFICINADEPARTAMENTO");

            entity.HasOne(d => d.SecuencialpersonaresponsableNavigation).WithMany(p => p.Activos)
                .HasForeignKey(d => d.Secuencialpersonaresponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_PERSONA_RESPONSABLE");
        });

        modelBuilder.Entity<ActivoActivacion>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivo);

            entity.ToTable("ACTIVO_ACTIVACION", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivo)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Secuencialpersonarespini).HasColumnName("SECUENCIALPERSONARESPINI");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithOne(p => p.ActivoActivacion)
                .HasForeignKey<ActivoActivacion>(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_ACTIVACION_ACTIVO");
        });

        modelBuilder.Entity<ActivoActivodiferido>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivo).HasName("PK_ACTIVO_PLAZOVENCIMIENTO");

            entity.ToTable("ACTIVO_ACTIVODIFERIDO", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivo)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Plazo).HasColumnName("PLAZO");
            entity.Property(e => e.Valorasegurado)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VALORASEGURADO");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithOne(p => p.ActivoActivodiferido)
                .HasForeignKey<ActivoActivodiferido>(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_PLAZOVENCIMIENTO_ACTIVO");
        });

        modelBuilder.Entity<ActivoArea>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivo);

            entity.ToTable("ACTIVO_AREA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivo)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialarea).HasColumnName("SECUENCIALAREA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithOne(p => p.ActivoArea)
                .HasForeignKey<ActivoArea>(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_AREA_ACTIVO");

            entity.HasOne(d => d.SecuencialareaNavigation).WithMany(p => p.ActivoAreas)
                .HasForeignKey(d => d.Secuencialarea)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_AREA_AREA");
        });

        modelBuilder.Entity<ActivoBaja>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivo).HasName("ACTIVO_BAJA_PK");

            entity.ToTable("ACTIVO_BAJA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivo)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Detalleautorizacion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DETALLEAUTORIZACION");
            entity.Property(e => e.Fechabaja)
                .HasColumnType("datetime")
                .HasColumnName("FECHABAJA");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Motivo)
                .HasMaxLength(100)
                .HasColumnName("MOTIVO");
            entity.Property(e => e.Secuencialmotivobaja).HasColumnName("SECUENCIALMOTIVOBAJA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithOne(p => p.ActivoBaja)
                .HasForeignKey<ActivoBaja>(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ACTIVO_BAJA_R01");

            entity.HasOne(d => d.SecuencialmotivobajaNavigation).WithMany(p => p.ActivoBajas)
                .HasForeignKey(d => d.Secuencialmotivobaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_BAJA_MOTIVO_ACTIVOBAJA");
        });

        modelBuilder.Entity<ActivoDepreciadototal>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivo);

            entity.ToTable("ACTIVO_DEPRECIADOTOTAL", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivo)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(25)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithOne(p => p.ActivoDepreciadototal)
                .HasForeignKey<ActivoDepreciadototal>(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVO_DEPRECIADOTOTAL_ACTIVO");
        });

        modelBuilder.Entity<Activoadjunto>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOADJUNTO", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Contenttype)
                .HasMaxLength(200)
                .HasColumnName("CONTENTTYPE");
            entity.Property(e => e.Fecharegistro)
                .HasColumnType("datetime")
                .HasColumnName("FECHAREGISTRO");
            entity.Property(e => e.Filedata).HasColumnName("FILEDATA");
            entity.Property(e => e.Filename)
                .HasMaxLength(500)
                .HasColumnName("FILENAME");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activoadjuntos)
                .HasForeignKey(d => d.Secuencialactivo)
                .HasConstraintName("FK_ACTIVOADJUNTO_ACTIVO");
        });

        modelBuilder.Entity<Activobajalote>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOBAJALOTE", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuarioingreso)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIOINGRESO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialmotivobaja).HasColumnName("SECUENCIALMOTIVOBAJA");

            entity.HasOne(d => d.SecuencialmotivobajaNavigation).WithMany(p => p.Activobajalotes)
                .HasForeignKey(d => d.Secuencialmotivobaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOBAJALOTE_MOTIVOBAJA");
        });

        modelBuilder.Entity<Activobooleana>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOBOOLEANA", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Codigocaracteristica }, "IX_ACTIVOBOOLEANA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valor).HasColumnName("VALOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Activobooleanas)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOBOOLEANA_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activobooleanas)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOBOOLEANA_DIVISION");
        });

        modelBuilder.Entity<Activocaracteristicalistum>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_DIVISIONLISTA");

            entity.ToTable("ACTIVOCARACTERISTICALISTA", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Secuencialcaracteristicalista }, "IX_ACTIVOCARACTERISTICALISTA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Secuencialcaracteristicalista).HasColumnName("SECUENCIALCARACTERISTICALISTA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activocaracteristicalista)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONLISTA_DIVISION");

            entity.HasOne(d => d.SecuencialcaracteristicalistaNavigation).WithMany(p => p.Activocaracteristicalista)
                .HasForeignKey(d => d.Secuencialcaracteristicalista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONLISTA_CARACTERISTICALISTA");
        });

        modelBuilder.Entity<ActivoeventualGaranthipotecar>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOEVENTUAL_GARANTHIPOTECAR", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Fechamaquina).HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema).HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Secuencialgarantiahipotecaria).HasColumnName("SECUENCIALGARANTIAHIPOTECARIA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.ActivoeventualGaranthipotecars)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOEVENTUAL_GARANTHIPOTECAR_ACTIVO");
        });

        modelBuilder.Entity<ActivoeventualGarantprendarium>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOEVENTUAL_GARANTPRENDARIA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Fechamaquina).HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema).HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Secuencialgarantiaprendaria).HasColumnName("SECUENCIALGARANTIAPRENDARIA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.ActivoeventualGarantprendaria)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOEVENTUAL_GARANTPRENDARIA_ACTIVO");
        });

        modelBuilder.Entity<Activofecha>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOFECHA", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Codigocaracteristica }, "IX_ACTIVOFECHA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valor)
                .HasColumnType("datetime")
                .HasColumnName("VALOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Activofechas)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOFECHA_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activofechas)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOFECHA_DIVISION");
        });

        modelBuilder.Entity<Activoinformacionanterior>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivo);

            entity.ToTable("ACTIVOINFORMACIONANTERIOR", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivo)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Codigoanterior)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODIGOANTERIOR");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithOne(p => p.Activoinformacionanterior)
                .HasForeignKey<Activoinformacionanterior>(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOINFORMACIONANTERIOR_ACTIVO");
        });

        modelBuilder.Entity<Activomejora>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOMEJORA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Observacion)
                .HasMaxLength(500)
                .HasColumnName("OBSERVACION");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valor)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VALOR");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activomejoras)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOMEJORA_ACTIVO");
        });

        modelBuilder.Entity<Activonumerica>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVONUMERICA", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Codigocaracteristica }, "IX_ACTIVONUMERICA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valordecimal).HasColumnName("VALORDECIMAL");
            entity.Property(e => e.Valorentero).HasColumnName("VALORENTERO");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Activonumericas)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVONUMERICA_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activonumericas)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVONUMERICA_DIVISION");
        });

        modelBuilder.Entity<Activooficinaprorrateo>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_ACTIVOOFICINAPORCENPRORRATEO");

            entity.ToTable("ACTIVOOFICINAPRORRATEO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Secuencialoficina }, "IX_ACTIVOOFICINAPRORRATEO")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Porcentaje)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCENTAJE");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activooficinaprorrateos)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOOFICINAPORCENPRORRATEO_ACTIVO");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Activooficinaprorrateos)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOOFICINAPRORRATEO_OFICINA");
        });

        modelBuilder.Entity<Activooficinaprorrateoarea>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOOFICINAPRORRATEOAREA", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivooficinaporrateo, e.Secuencialarea }, "IX_ACTIVOOFICINAPRORRATEOAREA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Porcentaje)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCENTAJE");
            entity.Property(e => e.Secuencialactivooficinaporrateo).HasColumnName("SECUENCIALACTIVOOFICINAPORRATEO");
            entity.Property(e => e.Secuencialarea).HasColumnName("SECUENCIALAREA");

            entity.HasOne(d => d.SecuencialactivooficinaporrateoNavigation).WithMany(p => p.Activooficinaprorrateoareas)
                .HasForeignKey(d => d.Secuencialactivooficinaporrateo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOOFICINAPRORRATEOAREA_ACTIVOOFICINAPRORRATEO");
        });

        modelBuilder.Entity<Activotexto>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ACTIVOTEXTO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Codigocaracteristica }, "IX_ACTIVOTEXTO")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valor)
                .HasMaxLength(500)
                .HasColumnName("VALOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Activotextos)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOTEXTO_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Activotextos)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ACTIVOTEXTO_DIVISION");
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("AREA_PK");

            entity.ToTable("AREA", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => e.Secuencialempresa, "IX_AREA").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigo)
                .HasMaxLength(40)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Codigotipoarea)
                .HasMaxLength(20)
                .HasColumnName("CODIGOTIPOAREA");
            entity.Property(e => e.Esoperativa).HasColumnName("ESOPERATIVA");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Pordefecto).HasColumnName("PORDEFECTO");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");

            entity.HasOne(d => d.CodigotipoareaNavigation).WithMany(p => p.Areas)
                .HasForeignKey(d => d.Codigotipoarea)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AREA_TIPOAREA");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Areas)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("AREA_R01");
        });

        modelBuilder.Entity<Avaluo>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("AVALUO_PK");

            entity.ToTable("AVALUO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Fechaavaluo }, "AVALUO_I01")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Concepto)
                .HasMaxLength(300)
                .HasColumnName("CONCEPTO");
            entity.Property(e => e.Depreciacionacumuladaactual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DEPRECIACIONACUMULADAACTUAL");
            entity.Property(e => e.Fechaavaluo)
                .HasColumnType("datetime")
                .HasColumnName("FECHAAVALUO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Porctjdepreciacionacumulada)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCTJDEPRECIACIONACUMULADA");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valoractual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VALORACTUAL");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Avaluos)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("AVALUO_R01");
        });

        modelBuilder.Entity<Banco>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("BANCO_PK");

            entity.ToTable("BANCO", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Aba)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("ABA");
            entity.Property(e => e.Chips)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("CHIPS");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Codigotipobanco)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("CODIGOTIPOBANCO");
            entity.Property(e => e.Direccionbancobeneficiario)
                .HasMaxLength(500)
                .HasColumnName("DIRECCIONBANCOBENEFICIARIO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Fed)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("FED");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Nombrebancobeneficiario)
                .HasMaxLength(100)
                .HasColumnName("NOMBREBANCOBENEFICIARIO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Swift)
                .HasMaxLength(20)
                .IsFixedLength()
                .HasColumnName("SWIFT");

            entity.HasOne(d => d.CodigotipobancoNavigation).WithMany(p => p.Bancos)
                .HasForeignKey(d => d.Codigotipobanco)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("BANCO_R01");
        });

        modelBuilder.Entity<BancoFormatoestadoctaban>(entity =>
        {
            entity.HasKey(e => e.Secuencialbanco).HasName("BANCO_FORMATOESTADOCTABAN_PK");

            entity.ToTable("BANCO_FORMATOESTADOCTABAN", "FBS_GENERALES");

            entity.Property(e => e.Secuencialbanco)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALBANCO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Separador)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("SEPARADOR");
            entity.Property(e => e.Ubicaciondocumentobancario).HasColumnName("UBICACIONDOCUMENTOBANCARIO");
            entity.Property(e => e.Ubicacionvalor).HasColumnName("UBICACIONVALOR");

            entity.HasOne(d => d.SecuencialbancoNavigation).WithOne(p => p.BancoFormatoestadoctaban)
                .HasForeignKey<BancoFormatoestadoctaban>(d => d.Secuencialbanco)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("BANCO_FORMATOESTADOCTABAN_R01");
        });

        modelBuilder.Entity<Bancoempresa>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("BANCOEMPRESA_PK");

            entity.ToTable("BANCOEMPRESA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialbanco, e.Secuencialempresa }, "BANCOEMPRESA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialbanco).HasColumnName("SECUENCIALBANCO");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");

            entity.HasOne(d => d.SecuencialbancoNavigation).WithMany(p => p.Bancoempresas)
                .HasForeignKey(d => d.Secuencialbanco)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("BANCOEMPRESA_R01");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Bancoempresas)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("BANCOEMPRESA_R02");
        });

        modelBuilder.Entity<Calculo>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("CALCULO_PK");

            entity.ToTable("CALCULO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialactivo, e.Fechacalculo }, "CALCULO_I01")
                .IsUnique()
                .HasFillFactor(100);

            entity.HasIndex(e => new { e.Secuencial, e.Secuencialactivo }, "IX_CALCULO").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Depreciacionacumulada)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DEPRECIACIONACUMULADA");
            entity.Property(e => e.Depreciacionperiodo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DEPRECIACIONPERIODO");
            entity.Property(e => e.Estadepreciadototal).HasColumnName("ESTADEPRECIADOTOTAL");
            entity.Property(e => e.Fechacalculo)
                .HasColumnType("datetime")
                .HasColumnName("FECHACALCULO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Incremento)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("INCREMENTO");
            entity.Property(e => e.Indicecorreccion)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("INDICECORRECCION");
            entity.Property(e => e.Porcentajedepreciacionperiodo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCENTAJEDEPRECIACIONPERIODO");
            entity.Property(e => e.Porctjdepreciacionacumulada)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCTJDEPRECIACIONACUMULADA");
            entity.Property(e => e.Saldolibros)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SALDOLIBROS");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Valoranterior)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VALORANTERIOR");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Calculos)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CALCULO_R01");
        });

        modelBuilder.Entity<Calculooficina>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("CALCULOOFICINA_PK");

            entity.ToTable("CALCULOOFICINA", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialoficina, e.Fechacalculo, e.Esdiferido }, "CALCULOOFICINA_I01")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Secuencialoficina, "IX_CALCULOOFICINA").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Esdiferido).HasColumnName("ESDIFERIDO");
            entity.Property(e => e.Eseventual).HasColumnName("ESEVENTUAL");
            entity.Property(e => e.Fechacalculo)
                .HasColumnType("datetime")
                .HasColumnName("FECHACALCULO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Calculooficinas)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CALCULOOFICINA_OFICINA");
        });

        modelBuilder.Entity<Calculooficinacalculo>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("CALCULOOFICINACALCULO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialcalculooficina, e.Secuencialcalculo }, "IX_CALCULOOFICINACALCULO")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Secuencialcalculo).HasColumnName("SECUENCIALCALCULO");
            entity.Property(e => e.Secuencialcalculooficina).HasColumnName("SECUENCIALCALCULOOFICINA");

            entity.HasOne(d => d.SecuencialcalculoNavigation).WithMany(p => p.Calculooficinacalculos)
                .HasForeignKey(d => d.Secuencialcalculo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CALCULOOFICINACALCULO_CALCULO");

            entity.HasOne(d => d.SecuencialcalculooficinaNavigation).WithMany(p => p.Calculooficinacalculos)
                .HasForeignKey(d => d.Secuencialcalculooficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CALCULOOFICINACALCULO_CALCULOOFICINA");
        });

        modelBuilder.Entity<Calendario>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("CALENDARIO_PK");

            entity.ToTable("CALENDARIO", "FBS_GENERALES", tb => tb.HasTrigger("alerta_fincierre"));

            entity.HasIndex(e => e.Secuencialempresa, "CALENDARIO_I01").HasFillFactor(80);

            entity.HasIndex(e => new { e.Secuencialempresa, e.Fechasistema }, "CALENDARIO_IX")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.Fechasistema, e.Estacerrado, e.Esferiado }, "IX_CALENDARIO_FECHA_CERRADO_FERIADO");

            entity.HasIndex(e => new { e.Secuencialempresa, e.Estacerrado }, "IX_CALENDARIO_SECUENCIALEMPRESA_ESTACERRADO").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Esdepago)
                .HasDefaultValue(true)
                .HasColumnName("ESDEPAGO");
            entity.Property(e => e.Esferiado).HasColumnName("ESFERIADO");
            entity.Property(e => e.Eshabil).HasColumnName("ESHABIL");
            entity.Property(e => e.Estacerrado).HasColumnName("ESTACERRADO");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Calendarios)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CALENDARIO_R01");
        });

        modelBuilder.Entity<Calificacionriesgomicrofactoring>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("CALIFICACIONRIESGOMICROFACTORING", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(250)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Calificacionriesgomicrofactorings)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CALIFICACIONRIESGOMICROFACTORING_EMPRESA");
        });

        modelBuilder.Entity<Campodireccion>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("CAMPODIRECCION", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Masusado).HasColumnName("MASUSADO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Posiblenombre).HasColumnName("POSIBLENOMBRE");
        });

        modelBuilder.Entity<Campoparametro>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("CAMPOPARAMETRO_PK");

            entity.ToTable("CAMPOPARAMETRO", "FBS_GENERALES");

            entity.Property(e => e.Secuencial)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIAL");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Estexto).HasColumnName("ESTEXTO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<CampoparametroTexto>(entity =>
        {
            entity.HasKey(e => e.Secuencialcampoparametro).HasName("CAMPOPARAMETRO_TEXTO_PK");

            entity.ToTable("CAMPOPARAMETRO_TEXTO", "FBS_GENERALES");

            entity.Property(e => e.Secuencialcampoparametro)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALCAMPOPARAMETRO");
            entity.Property(e => e.Codigotipodato)
                .HasMaxLength(100)
                .HasColumnName("CODIGOTIPODATO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Maximalongitud).HasColumnName("MAXIMALONGITUD");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialcampoparametroNavigation).WithOne(p => p.CampoparametroTexto)
                .HasForeignKey<CampoparametroTexto>(d => d.Secuencialcampoparametro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CAMPOPARAMETRO_TEXTO_R01");
        });

        modelBuilder.Entity<Campoparametrovalorlistum>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("CAMPOPARAMETROVALORLISTA_PK");

            entity.ToTable("CAMPOPARAMETROVALORLISTA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialcampoparametro).HasColumnName("SECUENCIALCAMPOPARAMETRO");

            entity.HasOne(d => d.SecuencialcampoparametroNavigation).WithMany(p => p.Campoparametrovalorlista)
                .HasForeignKey(d => d.Secuencialcampoparametro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CAMPOPARAMETROVALORLISTA_R01");
        });

        modelBuilder.Entity<Caracteristica>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("CARACTERISTICA", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Esobligatorio).HasColumnName("ESOBLIGATORIO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(1000)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Orden).HasColumnName("ORDEN");
        });

        modelBuilder.Entity<CaracteristicaBooleana>(entity =>
        {
            entity.HasKey(e => e.Codigocaracteristica).HasName("PK_CARACTERISTICABOLEANA");

            entity.ToTable("CARACTERISTICA_BOOLEANA", "FBS_GENERALES");

            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithOne(p => p.CaracteristicaBooleana)
                .HasForeignKey<CaracteristicaBooleana>(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICABOLEANA_CARACTERISTICA1");
        });

        modelBuilder.Entity<CaracteristicaFecha>(entity =>
        {
            entity.HasKey(e => e.Codigocaracteristica).HasName("PK_CARACTERISTICAFECHA");

            entity.ToTable("CARACTERISTICA_FECHA", "FBS_GENERALES");

            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Fechadefecto)
                .HasColumnType("datetime")
                .HasColumnName("FECHADEFECTO");
            entity.Property(e => e.Fechafin)
                .HasColumnType("datetime")
                .HasColumnName("FECHAFIN");
            entity.Property(e => e.Fechainicio)
                .HasColumnType("datetime")
                .HasColumnName("FECHAINICIO");
            entity.Property(e => e.Formatofecha)
                .HasMaxLength(20)
                .HasColumnName("FORMATOFECHA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithOne(p => p.CaracteristicaFecha)
                .HasForeignKey<CaracteristicaFecha>(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICAFECHA_CARACTERISTICA1");
        });

        modelBuilder.Entity<CaracteristicaNumerica>(entity =>
        {
            entity.HasKey(e => e.Codigocaracteristica).HasName("PK_CARACTERISTICADECIMAL");

            entity.ToTable("CARACTERISTICA_NUMERICA", "FBS_GENERALES");

            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Precisiondecimal).HasColumnName("PRECISIONDECIMAL");
            entity.Property(e => e.Precisionentero).HasColumnName("PRECISIONENTERO");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithOne(p => p.CaracteristicaNumerica)
                .HasForeignKey<CaracteristicaNumerica>(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICANUMERICA_CARACTERISTICA");
        });

        modelBuilder.Entity<CaracteristicaTexto>(entity =>
        {
            entity.HasKey(e => e.Codigocaracteristica).HasName("PK_CARACTERISTICATEXTO_1");

            entity.ToTable("CARACTERISTICA_TEXTO", "FBS_GENERALES");

            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Mayusculas).HasColumnName("MAYUSCULAS");
            entity.Property(e => e.Numerocaracteres).HasColumnName("NUMEROCARACTERES");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Regularexpression)
                .HasMaxLength(200)
                .HasColumnName("REGULAREXPRESSION");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithOne(p => p.CaracteristicaTexto)
                .HasForeignKey<CaracteristicaTexto>(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICATEXTO_CARACTERISTICA1");
        });

        modelBuilder.Entity<Caracteristicalistamultiple>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("CARACTERISTICALISTAMULTIPLE", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Orden).HasColumnName("ORDEN");
            entity.Property(e => e.Peso)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PESO");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Caracteristicalistamultiples)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICALISTAMULTIPLE_CARACTERISTICA");
        });

        modelBuilder.Entity<Caracteristicalistum>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_CARACTERISTICA_ITEMLISTA");

            entity.ToTable("CARACTERISTICALISTA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Orden).HasColumnName("ORDEN");
            entity.Property(e => e.Peso)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PESO");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Caracteristicalista)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICA_ITEMLISTA_CARACTERISTICA");
        });

        modelBuilder.Entity<Caracteristicatipocaracterist>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("CARACTERISTICATIPOCARACTERIST", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Codigocaracteristica, e.Codigotipocaracteristica }, "IX_CARACTERISTICATIPOCARACTERIST")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Codigotipocaracteristica)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CODIGOTIPOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Caracteristicatipocaracterists)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICATIPOCARACTERIST_CARACTERISTICA");

            entity.HasOne(d => d.CodigotipocaracteristicaNavigation).WithMany(p => p.Caracteristicatipocaracterists)
                .HasForeignKey(d => d.Codigotipocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CARACTERISTICATIPOCARACTERIST_TIPOCARACTERISTICA");
        });

        modelBuilder.Entity<Codigopresupuestario>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("CODIGOPRESUPUESTARIO", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<CondicionCtacblevalorizacion>(entity =>
        {
            entity.HasKey(e => e.Secuencialcondicion);

            entity.ToTable("CONDICION_CTACBLEVALORIZACION", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialcondicion)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALCONDICION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialcuentactablevalorizacion).HasColumnName("SECUENCIALCUENTACTABLEVALORIZACION");

            entity.HasOne(d => d.SecuencialcondicionNavigation).WithOne(p => p.CondicionCtacblevalorizacion)
                .HasForeignKey<CondicionCtacblevalorizacion>(d => d.Secuencialcondicion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONDICION_CTACBLEVALORIZACION_DIVISIONESTRUCTURAACTFIJO_COND");
        });

        modelBuilder.Entity<CondicionCuentacontable>(entity =>
        {
            entity.HasKey(e => e.Secuencialcondicion);

            entity.ToTable("CONDICION_CUENTACONTABLE", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialcondicion)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALCONDICION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Porcentajedepreciaciacion)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("PORCENTAJEDEPRECIACIACION");
            entity.Property(e => e.Secuencialctacbledepreciacion).HasColumnName("SECUENCIALCTACBLEDEPRECIACION");
            entity.Property(e => e.Secuencialcuentacontabledepreciados).HasColumnName("SECUENCIALCUENTACONTABLEDEPRECIADOS");
            entity.Property(e => e.Secuencialcuentacontablegasto).HasColumnName("SECUENCIALCUENTACONTABLEGASTO");

            entity.HasOne(d => d.SecuencialcondicionNavigation).WithOne(p => p.CondicionCuentacontable)
                .HasForeignKey<CondicionCuentacontable>(d => d.Secuencialcondicion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONDICION_CUENTACONTABLE_DIVISIONESTRUCTURAACTFIJO_COND");
        });

        modelBuilder.Entity<Control>(entity =>
        {
            entity.ToTable("CONTROL", "FBS_ACTIVOSFIJOS", tb => tb.HasComment("Tabla padre para gestion de control de activos fijos"));

            entity.HasIndex(e => new { e.Fecha, e.Secuencialoficina }, "UQ_CONTROL_FECHA_SECUENCIALOFICINA").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Estado).HasColumnName("ESTADO");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Fechacliente)
                .HasColumnType("datetime")
                .HasColumnName("FECHACLIENTE");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Controls)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONTROL_OFICINA");
        });

        modelBuilder.Entity<Controldetalle>(entity =>
        {
            entity.ToTable("CONTROLDETALLE", "FBS_ACTIVOSFIJOS", tb => tb.HasComment("Tabla para registrar los activos dentro de cada control de agencias"));

            entity.HasIndex(e => new { e.Idcontrol, e.Secuencialactivo }, "UQ_CONTROLDETALLE_ACTIVOID_IDCONTROL").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Activo).HasColumnName("ACTIVO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Fechacliente)
                .HasColumnType("datetime")
                .HasColumnName("FECHACLIENTE");
            entity.Property(e => e.Idcontrol).HasColumnName("IDCONTROL");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");

            entity.HasOne(d => d.IdcontrolNavigation).WithMany(p => p.Controldetalles)
                .HasForeignKey(d => d.Idcontrol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONTROLDETALLE_CONTROL");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Controldetalles)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CONTROLDETALLE_ACTIVO");
        });

        modelBuilder.Entity<CostoActividadeconomicaDivisionpolitica>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_COSTO_ACTIVIDADECONOMICA_UBICACIONGEOGRAFICA");

            entity.ToTable("COSTO_ACTIVIDADECONOMICA_DIVISIONPOLITICA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialactividadeconomica, e.Secuencialdivisionpolitica, e.Estaactivo }, "IX_COSTO_ACTIVIDADECONOMICA_DIVISIONPOLITICA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Costo)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("COSTO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactividadeconomica).HasColumnName("SECUENCIALACTIVIDADECONOMICA");
            entity.Property(e => e.Secuencialdivisionpolitica).HasColumnName("SECUENCIALDIVISIONPOLITICA");

            entity.HasOne(d => d.SecuencialactividadeconomicaNavigation).WithMany(p => p.CostoActividadeconomicaDivisionpoliticas)
                .HasForeignKey(d => d.Secuencialactividadeconomica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_COSTO_ACTIVIDADECONOMICA_DIVISIONPOLITICA_ACTIVIDADECONOMICA");

            entity.HasOne(d => d.SecuencialdivisionpoliticaNavigation).WithMany(p => p.CostoActividadeconomicaDivisionpoliticas)
                .HasForeignKey(d => d.Secuencialdivisionpolitica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_COSTO_ACTIVIDADECONOMICA_DIVISIONPOLITICA_DIVISIONPOLITICA");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("DEPARTAMENTO_PK");

            entity.ToTable("DEPARTAMENTO", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Esparaactivosfijos).HasColumnName("ESPARAACTIVOSFIJOS");
            entity.Property(e => e.Esparaproveduria).HasColumnName("ESPARAPROVEDURIA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Siglas)
                .HasMaxLength(6)
                .IsFixedLength()
                .HasColumnName("SIGLAS");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Departamentos)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DEPARTAMENTO_R01");
        });

        modelBuilder.Entity<Detallepresupuestoglobal>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DETALLEPRESUPUESTOGLOBAL", "FBS_GENERALES");

            entity.HasIndex(e => e.Secuencial, "IX_DETALLEPRESUPUESTOGLOBAL").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigopresupuestario)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODIGOPRESUPUESTARIO");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Secuencialdivision).HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Valor)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VALOR");

            entity.HasOne(d => d.CodigopresupuestarioNavigation).WithMany(p => p.Detallepresupuestoglobals)
                .HasForeignKey(d => d.Codigopresupuestario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DETALLEPRESUPUESTOGLOBAL_CODIGOPRESUPUESTARIO");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithMany(p => p.Detallepresupuestoglobals)
                .HasForeignKey(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DETALLEPRESUPUESTOGLOBAL_DIVISION");
        });

        modelBuilder.Entity<Diferenciatabla>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DIFERENCIATABLA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Registrodiferente).HasColumnName("REGISTRODIFERENTE");
            entity.Property(e => e.Tabla)
                .HasMaxLength(500)
                .HasColumnName("TABLA");
            entity.Property(e => e.Tiempo).HasColumnName("TIEMPO");
        });

        modelBuilder.Entity<Directivo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("DIRECTIVO_PK");

            entity.ToTable("DIRECTIVO", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(40)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialpersonanatural).HasColumnName("SECUENCIALPERSONANATURAL");
        });

        modelBuilder.Entity<Directivoparientevinculado>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("DIRECTIVOPARIENTEVINCULADO_PK");

            entity.ToTable("DIRECTIVOPARIENTEVINCULADO", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigodirectivo)
                .HasMaxLength(40)
                .HasColumnName("CODIGODIRECTIVO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Identificacionpariente)
                .HasMaxLength(20)
                .HasColumnName("IDENTIFICACIONPARIENTE");
            entity.Property(e => e.Nombreunidopariente)
                .HasMaxLength(200)
                .HasColumnName("NOMBREUNIDOPARIENTE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Parentesco)
                .HasMaxLength(100)
                .HasColumnName("PARENTESCO");

            entity.HasOne(d => d.CodigodirectivoNavigation).WithMany(p => p.Directivoparientevinculados)
                .HasForeignKey(d => d.Codigodirectivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DIRECTIVOPARIENTEVINCULADO_R01");
        });

        modelBuilder.Entity<Division>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("DIVISION_PK");

            entity.ToTable("DIVISION", "FBS_GENERALES");

            entity.HasIndex(e => e.Secuencialnivel, "DIVISION_I01").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigo)
                .HasMaxLength(40)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(800)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialnivel).HasColumnName("SECUENCIALNIVEL");

            entity.HasOne(d => d.SecuencialnivelNavigation).WithMany(p => p.Divisions)
                .HasForeignKey(d => d.Secuencialnivel)
                .HasConstraintName("DIVISION_R01");
        });

        modelBuilder.Entity<DivisionActiecontipoindustrium>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision);

            entity.ToTable("DIVISION_ACTIECONTIPOINDUSTRIA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialdivision, e.Codigotipoindustria }, "IX_DIVISION_ACTIECONTIPOINDUSTRIA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Codigotipoindustria)
                .HasMaxLength(10)
                .HasColumnName("CODIGOTIPOINDUSTRIA");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.CodigotipoindustriaNavigation).WithMany(p => p.DivisionActiecontipoindustria)
                .HasForeignKey(d => d.Codigotipoindustria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISION_ACTIECONTIPOINDUSTRIA_TIPOINDUSTRIA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.DivisionActiecontipoindustrium)
                .HasForeignKey<DivisionActiecontipoindustrium>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISION_ACTIECONTIPOINDUSTRIA_DIVISION");
        });

        modelBuilder.Entity<DivisionCodigordep>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision);

            entity.ToTable("DIVISION_CODIGORDEP", "FBS_GENERALES");

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Codigordep)
                .HasMaxLength(20)
                .HasColumnName("CODIGORDEP");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.DivisionCodigordep)
                .HasForeignKey<DivisionCodigordep>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISION_CODIGORDEP_DIVISION");
        });

        modelBuilder.Entity<DivisionEnlazaactiecon>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DIVISION_ENLAZAACTIECON", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivisionactiecon).HasColumnName("SECUENCIALDIVISIONACTIECON");
            entity.Property(e => e.Secuencialdivisionactieconcnbs).HasColumnName("SECUENCIALDIVISIONACTIECONCNBS");

            entity.HasOne(d => d.SecuencialdivisionactieconNavigation).WithMany(p => p.DivisionEnlazaactieconSecuencialdivisionactieconNavigations)
                .HasForeignKey(d => d.Secuencialdivisionactiecon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISION_ENLAZAACTIECON_DIVISION");

            entity.HasOne(d => d.SecuencialdivisionactieconcnbsNavigation).WithMany(p => p.DivisionEnlazaactieconSecuencialdivisionactieconcnbsNavigations)
                .HasForeignKey(d => d.Secuencialdivisionactieconcnbs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISION_ENLAZAACTIECON_DIVISION1");
        });

        modelBuilder.Entity<Divisionbooleana>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DIVISIONBOOLEANA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialdivision, e.Codigocaracteristica }, "IX_DIVISIONBOOLEANA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivision).HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Valor).HasColumnName("VALOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Divisionbooleanas)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONBOOLEANA_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithMany(p => p.Divisionbooleanas)
                .HasForeignKey(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONBOOLEANA_DIVISION");
        });

        modelBuilder.Entity<Divisioncaracteristicalistum>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_DIVISIONLISTA");

            entity.ToTable("DIVISIONCARACTERISTICALISTA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialdivision, e.Secuencialcaracteristicalista }, "IX_DIVISIONCARACTERISTICALISTA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialcaracteristicalista).HasColumnName("SECUENCIALCARACTERISTICALISTA");
            entity.Property(e => e.Secuencialdivision).HasColumnName("SECUENCIALDIVISION");

            entity.HasOne(d => d.SecuencialcaracteristicalistaNavigation).WithMany(p => p.Divisioncaracteristicalista)
                .HasForeignKey(d => d.Secuencialcaracteristicalista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONLISTA_CARACTERISTICALISTA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithMany(p => p.Divisioncaracteristicalista)
                .HasForeignKey(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONLISTA_DIVISION");
        });

        modelBuilder.Entity<DivisionestructuraactfijoCond>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision).HasName("DIVISIONESTRUCTURAACTFIJO_C_PK");

            entity.ToTable("DIVISIONESTRUCTURAACTFIJO_COND", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialcuentacontableactivo).HasColumnName("SECUENCIALCUENTACONTABLEACTIVO");
            entity.Property(e => e.Sedeprecia).HasColumnName("SEDEPRECIA");
            entity.Property(e => e.Sereexpresa).HasColumnName("SEREEXPRESA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.DivisionestructuraactfijoCond)
                .HasForeignKey<DivisionestructuraactfijoCond>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONESTRUCTURAACTFIJO_COND_DIVISION");
        });

        modelBuilder.Entity<Divisionfecha>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DIVISIONFECHA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialdivision, e.Codigocaracteristica }, "IX_DIVISIONFECHA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivision).HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Valor)
                .HasColumnType("datetime")
                .HasColumnName("VALOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Divisionfechas)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONFECHA_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithMany(p => p.Divisionfechas)
                .HasForeignKey(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONFECHA_DIVISION");
        });

        modelBuilder.Entity<Divisionnumerica>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DIVISIONNUMERICA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialdivision, e.Codigocaracteristica }, "IX_DIVISIONNUMERICA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivision).HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Valordecimal).HasColumnName("VALORDECIMAL");
            entity.Property(e => e.Valorentero).HasColumnName("VALORENTERO");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Divisionnumericas)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONNUMERICA_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithMany(p => p.Divisionnumericas)
                .HasForeignKey(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONNUMERICA_DIVISION");
        });

        modelBuilder.Entity<Divisionpolitica>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision);

            entity.ToTable("DIVISIONPOLITICA", "FBS_GENERALES");

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Esurbana).HasColumnName("ESURBANA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.Divisionpolitica)
                .HasForeignKey<Divisionpolitica>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONPOLITICA_DIVISION");
        });

        modelBuilder.Entity<Divisiontexto>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("DIVISIONTEXTO", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialdivision, e.Codigocaracteristica }, "IX_DIVISIONTEXTO")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigocaracteristica)
                .HasMaxLength(10)
                .HasColumnName("CODIGOCARACTERISTICA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivision).HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Valor)
                .HasMaxLength(500)
                .HasColumnName("VALOR");

            entity.HasOne(d => d.CodigocaracteristicaNavigation).WithMany(p => p.Divisiontextos)
                .HasForeignKey(d => d.Codigocaracteristica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONTEXTO_CARACTERISTICA");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithMany(p => p.Divisiontextos)
                .HasForeignKey(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DIVISIONTEXTO_DIVISION");
        });

        modelBuilder.Entity<EmpParmejecucionactivosfijo>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMP_PARMEJECUCIONACTIVOSFIJ_PK");

            entity.ToTable("EMP_PARMEJECUCIONACTIVOSFIJOS", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Diasdepreciacioneventuales).HasColumnName("DIASDEPRECIACIONEVENTUALES");
            entity.Property(e => e.Niveldeterminacondiciones).HasColumnName("NIVELDETERMINACONDICIONES");
            entity.Property(e => e.Numeroniveles).HasColumnName("NUMERONIVELES");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Porcentajevalorresidual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCENTAJEVALORRESIDUAL");
            entity.Property(e => e.Reversadepreciaciontotal).HasColumnName("REVERSADEPRECIACIONTOTAL");
            entity.Property(e => e.Sedepreciamensualmente).HasColumnName("SEDEPRECIAMENSUALMENTE");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpParmejecucionactivosfijo)
                .HasForeignKey<EmpParmejecucionactivosfijo>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMP_PARMEJECUCIONACTIVOSFIJOS_EMPRESA");
        });

        modelBuilder.Entity<Empofiperfiscalgenactacomi>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_EMPRESAPERFISCALGENACTACOMI");

            entity.ToTable("EMPOFIPERFISCALGENACTACOMI", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialempresa, e.Secuencialoficina }, "IX_EMPOFIPERFISCALGENACTACOMI").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Periodofiscal).HasColumnName("PERIODOFISCAL");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Ultimosecuencialactacomite).HasColumnName("ULTIMOSECUENCIALACTACOMITE");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Empofiperfiscalgenactacomis)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPOFIPERFISCALGENACTACOMI_EMPRESA");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("EMPRESA_PK");

            entity.ToTable("EMPRESA", "FBS_GENERALES");

            entity.HasIndex(e => e.Nombre, "EMPRESA_IX")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigooficinacontrol)
                .HasMaxLength(8)
                .IsFixedLength()
                .HasColumnName("CODIGOOFICINACONTROL");
            entity.Property(e => e.Codigopais)
                .HasMaxLength(20)
                .HasColumnName("CODIGOPAIS");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialmonedaoficial).HasColumnName("SECUENCIALMONEDAOFICIAL");
            entity.Property(e => e.Siglas)
                .HasMaxLength(100)
                .HasColumnName("SIGLAS");

            entity.HasOne(d => d.CodigopaisNavigation).WithMany(p => p.Empresas)
                .HasForeignKey(d => d.Codigopais)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SYS_C0031791");

            entity.HasOne(d => d.SecuencialmonedaoficialNavigation).WithMany(p => p.Empresas)
                .HasForeignKey(d => d.Secuencialmonedaoficial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_R01");
        });

        modelBuilder.Entity<EmpresaClaveseguridad>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("EMPRESA_CLAVESEGURIDAD", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Clave)
                .HasMaxLength(500)
                .HasColumnName("CLAVE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<EmpresaDocumento>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMPRESA_DOCUMENTO_PK");

            entity.ToTable("EMPRESA_DOCUMENTO", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Ultimonumerodocumentomov).HasColumnName("ULTIMONUMERODOCUMENTOMOV");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaDocumento)
                .HasForeignKey<EmpresaDocumento>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_DOCUMENTO_R01");
        });

        modelBuilder.Entity<EmpresaInformacioncontacto>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("PK_INFORMACIONCONTACTO");

            entity.ToTable("EMPRESA_INFORMACIONCONTACTO", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .HasColumnName("DIRECCION");
            entity.Property(e => e.Nit)
                .HasMaxLength(20)
                .HasColumnName("NIT");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(100)
                .HasColumnName("NOMBRECOMPLETO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaInformacioncontacto)
                .HasForeignKey<EmpresaInformacioncontacto>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_INFORMACIONCONTACTO_EMPRESA");
        });

        modelBuilder.Entity<EmpresaInformacionsri>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMPRESA_INFORMACIONSRI_PK");

            entity.ToTable("EMPRESA_INFORMACIONSRI", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Direccionmatriz)
                .HasMaxLength(100)
                .HasColumnName("DIRECCIONMATRIZ");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Idrepresentantelegal)
                .HasMaxLength(40)
                .HasColumnName("IDREPRESENTANTELEGAL");
            entity.Property(e => e.Numeroruc)
                .HasMaxLength(40)
                .HasColumnName("NUMERORUC");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Razonsocial)
                .HasMaxLength(100)
                .HasColumnName("RAZONSOCIAL");
            entity.Property(e => e.Ruccontador)
                .HasMaxLength(40)
                .HasColumnName("RUCCONTADOR");
            entity.Property(e => e.Telefono)
                .HasMaxLength(40)
                .HasColumnName("TELEFONO");
            entity.Property(e => e.Tipoidrepresentantelegal)
                .HasMaxLength(10)
                .HasColumnName("TIPOIDREPRESENTANTELEGAL");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaInformacionsri)
                .HasForeignKey<EmpresaInformacionsri>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_INFORMACIONSRI_R01");
        });

        modelBuilder.Entity<EmpresaNumcertifireten>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("PK_EMPRESA_NUMEROCERTIFICADORETENCION");

            entity.ToTable("EMPRESA_NUMCERTIFIRETEN", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Numerocertificado).HasColumnName("NUMEROCERTIFICADO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaNumcertifireten)
                .HasForeignKey<EmpresaNumcertifireten>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_NUMEROCERTIFICADORETENCION_EMPRESA");
        });

        modelBuilder.Entity<EmpresaParametrobusquedacli>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMPRESA_PARAMETROBUSQUEDACL_PK");

            entity.ToTable("EMPRESA_PARAMETROBUSQUEDACLI", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Buscapornumero).HasColumnName("BUSCAPORNUMERO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametrobusquedacli)
                .HasForeignKey<EmpresaParametrobusquedacli>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_PARAMETROBUSQUEDAC_R01");
        });

        modelBuilder.Entity<EmpresaParametrodivisiongeo>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMPRESA_PARAMETRODIVISIONGE_PK");

            entity.ToTable("EMPRESA_PARAMETRODIVISIONGEO", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialnivelrequeridonacimi).HasColumnName("SECUENCIALNIVELREQUERIDONACIMI");
            entity.Property(e => e.Secuencialnivelrequeridoreside).HasColumnName("SECUENCIALNIVELREQUERIDORESIDE");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametrodivisiongeo)
                .HasForeignKey<EmpresaParametrodivisiongeo>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_PARAMETRODIVISIONG_R01");

            entity.HasOne(d => d.SecuencialnivelrequeridonacimiNavigation).WithMany(p => p.EmpresaParametrodivisiongeoSecuencialnivelrequeridonacimiNavigations)
                .HasForeignKey(d => d.Secuencialnivelrequeridonacimi)
                .HasConstraintName("EMPRESA_PARAMETRODIVISIONG_R02");

            entity.HasOne(d => d.SecuencialnivelrequeridoresideNavigation).WithMany(p => p.EmpresaParametrodivisiongeoSecuencialnivelrequeridoresideNavigations)
                .HasForeignKey(d => d.Secuencialnivelrequeridoreside)
                .HasConstraintName("EMPRESA_PARAMETRODIVISIONG_R03");
        });

        modelBuilder.Entity<EmpresaParametrolog>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMPRESA_PARAMETROLOG_PK");

            entity.ToTable("EMPRESA_PARAMETROLOG", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.AlmacenalogaccCamclaprxinglot).HasColumnName("ALMACENALOGACC_CAMCLAPRXINGLOT");
            entity.Property(e => e.Almacenalogaccesousuario).HasColumnName("ALMACENALOGACCESOUSUARIO");
            entity.Property(e => e.AlmacenalogaccionCamclalot).HasColumnName("ALMACENALOGACCION_CAMCLALOT");
            entity.Property(e => e.AlmacenalogaccionCamferiado).HasColumnName("ALMACENALOGACCION_CAMFERIADO");
            entity.Property(e => e.AlmacenalogclaveIndividual).HasColumnName("ALMACENALOGCLAVE_INDIVIDUAL");
            entity.Property(e => e.AlmacenalogclaveLote).HasColumnName("ALMACENALOGCLAVE_LOTE");
            entity.Property(e => e.Almacenalogsalidausuario).HasColumnName("ALMACENALOGSALIDAUSUARIO");
            entity.Property(e => e.Almacenatiemporespuesta).HasColumnName("ALMACENATIEMPORESPUESTA");
            entity.Property(e => e.Despliegatiemporespuesta).HasColumnName("DESPLIEGATIEMPORESPUESTA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametrolog)
                .HasForeignKey<EmpresaParametrolog>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_PARAMETROLOG_R01");
        });

        modelBuilder.Entity<EmpresaParametromensajerium>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa).HasName("EMPRESA_PARAMETROMENSAJERIA_PK");

            entity.ToTable("EMPRESA_PARAMETROMENSAJERIA", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Enviamailexternocambioclaveind).HasColumnName("ENVIAMAILEXTERNOCAMBIOCLAVEIND");
            entity.Property(e => e.Enviamailexternocambioclavelot).HasColumnName("ENVIAMAILEXTERNOCAMBIOCLAVELOT");
            entity.Property(e => e.Enviamailinternocambioclaveind).HasColumnName("ENVIAMAILINTERNOCAMBIOCLAVEIND");
            entity.Property(e => e.Enviamailinternocambioclavelot).HasColumnName("ENVIAMAILINTERNOCAMBIOCLAVELOT");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametromensajerium)
                .HasForeignKey<EmpresaParametromensajerium>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESA_PARAMETROMENSAJERIAR01");
        });

        modelBuilder.Entity<EmpresaParametrooficonsoli>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa);

            entity.ToTable("EMPRESA_PARAMETROOFICONSOLI", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Esprincipal).HasColumnName("ESPRINCIPAL");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialoficinaconsolidado).HasColumnName("SECUENCIALOFICINACONSOLIDADO");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametrooficonsoli)
                .HasForeignKey<EmpresaParametrooficonsoli>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_PARAMETROOFICONSOLI_EMPRESA");

            entity.HasOne(d => d.SecuencialoficinaconsolidadoNavigation).WithMany(p => p.EmpresaParametrooficonsolis)
                .HasForeignKey(d => d.Secuencialoficinaconsolidado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_PARAMETROOFICONSOLI_DIVISION");
        });

        modelBuilder.Entity<EmpresaParametroplandecuenta>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa);

            entity.ToTable("EMPRESA_PARAMETROPLANDECUENTAS", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialtipodivisionplanctas).HasColumnName("SECUENCIALTIPODIVISIONPLANCTAS");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametroplandecuenta)
                .HasForeignKey<EmpresaParametroplandecuenta>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_PARAMETROPLANDECUENTAS_EMPRESA");

            entity.HasOne(d => d.SecuencialtipodivisionplanctasNavigation).WithMany(p => p.EmpresaParametroplandecuenta)
                .HasForeignKey(d => d.Secuencialtipodivisionplanctas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_PARAMETROPLANDECUENTAS_TIPODIVISION");
        });

        modelBuilder.Entity<EmpresaParametroporcentajeiva>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa);

            entity.ToTable("EMPRESA_PARAMETROPORCENTAJEIVA", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Codigousuarioregistra)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIOREGISTRA");
            entity.Property(e => e.Fechamaquinaingreso)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINAINGRESO");
            entity.Property(e => e.Fechasistemaingreso)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMAINGRESO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Porcentaje)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PORCENTAJE");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametroporcentajeiva)
                .HasForeignKey<EmpresaParametroporcentajeiva>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_PARAMETROPORCENTAJEIVA_EMPRESA");
        });

        modelBuilder.Entity<EmpresaParametroreposentencium>(entity =>
        {
            entity.HasKey(e => e.Secuencialempresa);

            entity.ToTable("EMPRESA_PARAMETROREPOSENTENCIA", "FBS_GENERALES");

            entity.Property(e => e.Secuencialempresa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Passwordftpcentral)
                .HasMaxLength(200)
                .HasColumnName("PASSWORDFTPCENTRAL");
            entity.Property(e => e.Pathdirectorioofdescon)
                .HasMaxLength(50)
                .HasColumnName("PATHDIRECTORIOOFDESCON");
            entity.Property(e => e.Pathservidorftpcentral)
                .HasMaxLength(50)
                .HasColumnName("PATHSERVIDORFTPCENTRAL");
            entity.Property(e => e.Urldirectorioofdescon)
                .HasMaxLength(50)
                .HasColumnName("URLDIRECTORIOOFDESCON");
            entity.Property(e => e.Urlservidorftpcentral)
                .HasMaxLength(20)
                .HasColumnName("URLSERVIDORFTPCENTRAL");
            entity.Property(e => e.Userftpcentral)
                .HasMaxLength(20)
                .HasColumnName("USERFTPCENTRAL");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithOne(p => p.EmpresaParametroreposentencium)
                .HasForeignKey<EmpresaParametroreposentencium>(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_PARAMETROREPOSENTENCIA_EMPRESA");
        });

        modelBuilder.Entity<EmpresaUsuariodocumento>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("EMPRESA_USUARIODOCUMENTO", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Codigousuario, e.Secuencialempresa }, "IX_EMPRESA_USUARIODOCUMENTO")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Codigousuario, "IX_EMPRESA_USUARIODOCUMENTO_1").HasFillFactor(80);

            entity.HasIndex(e => e.Secuencialempresa, "IX_EMPRESA_USUARIODOCUMENTO_2").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Ultimonumerodocumentomovimiento).HasColumnName("ULTIMONUMERODOCUMENTOMOVIMIENTO");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.EmpresaUsuariodocumentos)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EMPRESA_USUARIODOCUMENTO_EMPRESA");
        });

        modelBuilder.Entity<Empresaburocredito>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("EMPRESABUROCREDITO", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Claveservicio)
                .HasMaxLength(50)
                .HasColumnName("CLAVESERVICIO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Metodoservicio)
                .HasMaxLength(100)
                .HasColumnName("METODOSERVICIO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Pais)
                .HasMaxLength(10)
                .HasColumnName("PAIS");
            entity.Property(e => e.Secuencialreporte).HasColumnName("SECUENCIALREPORTE");
            entity.Property(e => e.Secuencialreportecredito).HasColumnName("SECUENCIALREPORTECREDITO");
            entity.Property(e => e.Urlservicio)
                .HasMaxLength(200)
                .HasColumnName("URLSERVICIO");
            entity.Property(e => e.Usuarioservicio)
                .HasMaxLength(50)
                .HasColumnName("USUARIOSERVICIO");
        });

        modelBuilder.Entity<Empresaimagenpersona>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("EMPRESAIMAGENPERSONA_PK");

            entity.ToTable("EMPRESAIMAGENPERSONA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Carpeta)
                .HasMaxLength(500)
                .HasColumnName("CARPETA");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Extension)
                .HasMaxLength(10)
                .HasColumnName("EXTENSION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Empresaimagenpersonas)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESAIMAGENPERSONA_R01");
        });

        modelBuilder.Entity<Empresatelefonica>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("EMPRESATELEFONICA_PK");

            entity.ToTable("EMPRESATELEFONICA", "FBS_GENERALES");

            entity.HasIndex(e => e.Codigopais, "EMPRESATELEFONICA_I01").HasFillFactor(80);

            entity.Property(e => e.Codigo)
                .HasMaxLength(6)
                .IsFixedLength()
                .HasColumnName("CODIGO");
            entity.Property(e => e.Codigopais)
                .HasMaxLength(20)
                .HasColumnName("CODIGOPAIS");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.CodigopaisNavigation).WithMany(p => p.Empresatelefonicas)
                .HasForeignKey(d => d.Codigopais)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("EMPRESATELEFONICA_R01");
        });

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("ESTADO", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Estadoactivo>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("ESTADOACTIVO_PK");

            entity.ToTable("ESTADOACTIVO", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Estadofisicoactivo>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("ESTADOFISICOACTIVO", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<EstructactfijcondCuentasorden>(entity =>
        {
            entity.HasKey(e => e.Secdivisionestruactfijcond);

            entity.ToTable("ESTRUCTACTFIJCOND_CUENTASORDEN", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secdivisionestruactfijcond)
                .ValueGeneratedNever()
                .HasColumnName("SECDIVISIONESTRUACTFIJCOND");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Seccuentacbleordenacreedora).HasColumnName("SECCUENTACBLEORDENACREEDORA");
            entity.Property(e => e.Seccuentacbleordendeudora).HasColumnName("SECCUENTACBLEORDENDEUDORA");

            entity.HasOne(d => d.SecdivisionestruactfijcondNavigation).WithOne(p => p.EstructactfijcondCuentasorden)
                .HasForeignKey<EstructactfijcondCuentasorden>(d => d.Secdivisionestruactfijcond)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ESTRUCTACTFIJCOND_CUENTASORDEN_DIVISIONESTRUCTURAACTFIJO_COND");
        });

        modelBuilder.Entity<Fondocnb>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("FONDOCNBS", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<IdentificacionbancariaBanco>(entity =>
        {
            entity.HasKey(e => e.Secuencialbanco);

            entity.ToTable("IDENTIFICACIONBANCARIA_BANCO", "FBS_GENERALES");

            entity.Property(e => e.Secuencialbanco)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALBANCO");
            entity.Property(e => e.Aba)
                .HasMaxLength(20)
                .HasColumnName("ABA");
            entity.Property(e => e.Bic)
                .HasMaxLength(20)
                .HasColumnName("BIC");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Swift)
                .HasMaxLength(20)
                .HasColumnName("SWIFT");

            entity.HasOne(d => d.SecuencialbancoNavigation).WithOne(p => p.IdentificacionbancariaBanco)
                .HasForeignKey<IdentificacionbancariaBanco>(d => d.Secuencialbanco)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_IDENTIFICACIONBANCARIA_BANCO_BANCO");
        });

        modelBuilder.Entity<Impuestorentum>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("IMPUESTORENTA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Fraccionbasica, e.Fraccionexcedente, e.Periodofiscal, e.Estaactivo }, "IX_IMPUESTORENTA").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Fraccionbasica)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("FRACCIONBASICA");
            entity.Property(e => e.Fraccionexcedente)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("FRACCIONEXCEDENTE");
            entity.Property(e => e.Impuestofraccionbasica)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("IMPUESTOFRACCIONBASICA");
            entity.Property(e => e.Impuestofraccionexcedente)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("IMPUESTOFRACCIONEXCEDENTE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Periodofiscal).HasColumnName("PERIODOFISCAL");
        });

        modelBuilder.Entity<Indicecorreccion>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("INDICECORRECCION_PK");

            entity.ToTable("INDICECORRECCION", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialempresa, e.Secuencialmoneda, e.Fechaperiodo }, "INDICECORRECCION_I01")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Fechaperiodo)
                .HasColumnType("datetime")
                .HasColumnName("FECHAPERIODO");
            entity.Property(e => e.Indice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("INDICE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Periodoenmeses).HasColumnName("PERIODOENMESES");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Secuencialmoneda).HasColumnName("SECUENCIALMONEDA");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Indicecorreccions)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_INDICECORRECCION_EMPRESA");

            entity.HasOne(d => d.SecuencialmonedaNavigation).WithMany(p => p.Indicecorreccions)
                .HasForeignKey(d => d.Secuencialmoneda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_INDICECORRECCION_MONEDA");
        });

        modelBuilder.Entity<Institucionfinanciera>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("INSTITUCIONFINANCIERA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(50)
                .HasColumnName("ABREVIATURA");
            entity.Property(e => e.Esregulada).HasColumnName("ESREGULADA");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Mensaje>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("MENSAJE", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Lenguaje)
                .HasMaxLength(20)
                .HasColumnName("LENGUAJE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<Mensajerium>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("MENSAJERIA", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(5)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Esautomatico).HasColumnName("ESAUTOMATICO");
            entity.Property(e => e.IdSp).HasColumnName("ID_SP");
            entity.Property(e => e.NombreSp)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE_SP");
            entity.Property(e => e.Plantilla)
                .HasMaxLength(100)
                .HasColumnName("PLANTILLA");
        });

        modelBuilder.Entity<Monedum>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("MONEDA_PK");

            entity.ToTable("MONEDA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigopais)
                .HasMaxLength(20)
                .HasColumnName("CODIGOPAIS");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Simbolo)
                .HasMaxLength(10)
                .HasColumnName("SIMBOLO");

            entity.HasOne(d => d.CodigopaisNavigation).WithMany(p => p.Moneda)
                .HasForeignKey(d => d.Codigopais)
                .HasConstraintName("FK_MONEDA_PAIS");
        });

        modelBuilder.Entity<MotivoActivobaja>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("MOTIVO_ACTIVOBAJA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialcuentacontable).HasColumnName("SECUENCIALCUENTACONTABLE");
            entity.Property(e => e.Tienecuentabajapropia).HasColumnName("TIENECUENTABAJAPROPIA");
        });

        modelBuilder.Entity<Motivobajdivestructuactfijcond>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("MOTIVOBAJDIVESTRUCTUACTFIJCOND", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => new { e.Secuencialmotivoactivobaja, e.Secdivestructuraactivofijocond }, "IX_MOTIVOBAJDIVESTRUCTUACTFIJCOND")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secdivestructuraactivofijocond).HasColumnName("SECDIVESTRUCTURAACTIVOFIJOCOND");
            entity.Property(e => e.Secuencialcuentacontable).HasColumnName("SECUENCIALCUENTACONTABLE");
            entity.Property(e => e.Secuencialmotivoactivobaja).HasColumnName("SECUENCIALMOTIVOACTIVOBAJA");

            entity.HasOne(d => d.SecdivestructuraactivofijocondNavigation).WithMany(p => p.Motivobajdivestructuactfijconds)
                .HasForeignKey(d => d.Secdivestructuraactivofijocond)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MOTIVOBAJDIVESTRUCTUACTFIJCOND_DIVISIONESTRUCTURAACTFIJO_COND");

            entity.HasOne(d => d.SecuencialmotivoactivobajaNavigation).WithMany(p => p.Motivobajdivestructuactfijconds)
                .HasForeignKey(d => d.Secuencialmotivoactivobaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MOTIVOBAJDIVESTRUCTUACTFIJCOND_MOTIVO_ACTIVOBAJA");
        });

        modelBuilder.Entity<MovimientocontrolActivo>(entity =>
        {
            entity.HasKey(e => e.Secuencialmovimientocontrol).HasName("MOVIMIENTOCONTROL_ACTIVO_PK");

            entity.ToTable("MOVIMIENTOCONTROL_ACTIVO", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => e.Secuencialdivestructuraactfijo, "MOVIMIENTOCONTROL_ACTIVO_I01").HasFillFactor(100);

            entity.Property(e => e.Secuencialmovimientocontrol)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALMOVIMIENTOCONTROL");
            entity.Property(e => e.Secuencialcuentacontable).HasColumnName("SECUENCIALCUENTACONTABLE");
            entity.Property(e => e.Secuencialdivestructuraactfijo).HasColumnName("SECUENCIALDIVESTRUCTURAACTFIJO");

            entity.HasOne(d => d.SecuencialdivestructuraactfijoNavigation).WithMany(p => p.MovimientocontrolActivos)
                .HasForeignKey(d => d.Secuencialdivestructuraactfijo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MOVIMIENTOCONTROL_ACTIVO_DIVISIONESTRUCTURAACTFIJO_COND");
        });

        modelBuilder.Entity<NivelCodigointerno>(entity =>
        {
            entity.HasKey(e => e.Secuencialnivel);

            entity.ToTable("NIVEL_CODIGOINTERNO", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialnivel)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALNIVEL");
            entity.Property(e => e.Codigointerno)
                .HasMaxLength(50)
                .HasColumnName("CODIGOINTERNO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");

            entity.HasOne(d => d.SecuencialnivelNavigation).WithOne(p => p.NivelCodigointerno)
                .HasForeignKey<NivelCodigointerno>(d => d.Secuencialnivel)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NIVEL_CODIGOINTERNO_NIVELDIVISION");
        });

        modelBuilder.Entity<Niveldivision>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("NIVELDIVISION_PK");

            entity.ToTable("NIVELDIVISION", "FBS_GENERALES");

            entity.HasIndex(e => e.Secuencialtipodivision, "NIVELDIVISION_I01").HasFillFactor(80);

            entity.HasIndex(e => new { e.Nivel, e.Secuencialtipodivision }, "NonClusteredIndex-20130410-215704")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Nivel).HasColumnName("NIVEL");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialtipodivision).HasColumnName("SECUENCIALTIPODIVISION");

            entity.HasOne(d => d.SecuencialtipodivisionNavigation).WithMany(p => p.Niveldivisions)
                .HasForeignKey(d => d.Secuencialtipodivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("NIVELDIVISION_R01");
        });

        modelBuilder.Entity<Oficina>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision).HasName("OFICINA_PK");

            entity.ToTable("OFICINA", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => e.Secuencialempresa, "OFICINA_I01").HasFillFactor(80);

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Cadenaconexionbasedatoslocal)
                .HasMaxLength(500)
                .HasColumnName("CADENACONEXIONBASEDATOSLOCAL");
            entity.Property(e => e.Ciudad)
                .HasMaxLength(60)
                .HasColumnName("CIUDAD");
            entity.Property(e => e.Codigooficinacontrol)
                .HasMaxLength(8)
                .IsFixedLength()
                .HasColumnName("CODIGOOFICINACONTROL");
            entity.Property(e => e.Desconectada).HasColumnName("DESCONECTADA");
            entity.Property(e => e.Esoperativa).HasColumnName("ESOPERATIVA");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Fechacierrecontable)
                .HasColumnType("datetime")
                .HasColumnName("FECHACIERRECONTABLE");
            entity.Property(e => e.Numerocontable).HasColumnName("NUMEROCONTABLE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Puertoswitch).HasColumnName("PUERTOSWITCH");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Servidorimagenes)
                .HasMaxLength(100)
                .HasColumnName("SERVIDORIMAGENES");
            entity.Property(e => e.Servidorswitch)
                .HasMaxLength(500)
                .HasColumnName("SERVIDORSWITCH");
            entity.Property(e => e.Siglas)
                .HasMaxLength(8)
                .HasColumnName("SIGLAS");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.Oficina)
                .HasForeignKey<Oficina>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINA_R01");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Oficinas)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINA_R02");
        });

        modelBuilder.Entity<OficinaComplemento>(entity =>
        {
            entity.HasKey(e => e.Secuencialoficina);

            entity.ToTable("OFICINA_COMPLEMENTO", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencialoficina)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Codigodepartamento)
                .HasMaxLength(2)
                .HasColumnName("codigodepartamento");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivisionpolitica).HasColumnName("SECUENCIALDIVISIONPOLITICA");

            entity.HasOne(d => d.SecuencialdivisionpoliticaNavigation).WithMany(p => p.OficinaComplementos)
                .HasForeignKey(d => d.Secuencialdivisionpolitica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINA_COMPLEMENTO_DIVISIONPOLITICA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithOne(p => p.OficinaComplemento)
                .HasForeignKey<OficinaComplemento>(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINA_COMPLEMENTO_OFICINA");
        });

        modelBuilder.Entity<OficinaComplementosri>(entity =>
        {
            entity.HasKey(e => e.Secuencialoficina).HasName("OFICINA_COMPLEMENTOSRI_PK");

            entity.ToTable("OFICINA_COMPLEMENTOSRI", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencialoficina)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Autorizacion)
                .HasMaxLength(100)
                .HasColumnName("AUTORIZACION");
            entity.Property(e => e.Codigoestablecimiento)
                .HasMaxLength(6)
                .HasColumnName("CODIGOESTABLECIMIENTO");
            entity.Property(e => e.Codigoprovinciasri)
                .HasMaxLength(6)
                .HasColumnName("CODIGOPROVINCIASRI");
            entity.Property(e => e.Codigopuntoemision)
                .HasMaxLength(6)
                .HasColumnName("CODIGOPUNTOEMISION");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithOne(p => p.OficinaComplementosri)
                .HasForeignKey<OficinaComplementosri>(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINA_COMPLEMENTOSRI_R01");
        });

        modelBuilder.Entity<OficinaFirmante>(entity =>
        {
            entity.HasKey(e => e.Secuencialoficina).HasName("OFICINA_FIRMANTE_PK");

            entity.ToTable("OFICINA_FIRMANTE", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencialoficina)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Codigousuariofirmacarta)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIOFIRMACARTA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithOne(p => p.OficinaFirmante)
                .HasForeignKey<OficinaFirmante>(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINA_FIRMANTE_R01");
        });

        modelBuilder.Entity<OficinaGeolocalizacion>(entity =>
        {
            entity.HasKey(e => e.Secuencialoficina).HasName("OFICINA_GEOLOCALIZACION_PK");

            entity.ToTable("OFICINA_GEOLOCALIZACION", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencialoficina)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Latitud)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("LATITUD");
            entity.Property(e => e.Longitud)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("LONGITUD");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithOne(p => p.OficinaGeolocalizacion)
                .HasForeignKey<OficinaGeolocalizacion>(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINA_GEOLOCALIZACION_R01");
        });

        modelBuilder.Entity<Oficinaarea>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("OFICINAAREA_PK");

            entity.ToTable("OFICINAAREA", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => e.Secuencialoficina, "IX_OFICINAAREA").HasFillFactor(80);

            entity.HasIndex(e => new { e.Secuencialoficina, e.Secuencialarea }, "OFICINAAREA_I01")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialarea).HasColumnName("SECUENCIALAREA");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialareaNavigation).WithMany(p => p.Oficinaareas)
                .HasForeignKey(d => d.Secuencialarea)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINAAREA_R02");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Oficinaareas)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINAAREA_R01");
        });

        modelBuilder.Entity<Oficinadepartamento>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("OFICINADEPARTAMENTO_PK");

            entity.ToTable("OFICINADEPARTAMENTO", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => e.Secuencialoficina, "IX_OFICINADEPARTAMENTO").HasFillFactor(80);

            entity.HasIndex(e => e.Secuencialdepartamento, "IX_OFICINADEPARTAMENTO_1").HasFillFactor(80);

            entity.HasIndex(e => new { e.Secuencialoficina, e.Secuencialdepartamento }, "OFICINADEPARTAMENTO_I01")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactiva).HasColumnName("ESTAACTIVA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdepartamento).HasColumnName("SECUENCIALDEPARTAMENTO");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialdepartamentoNavigation).WithMany(p => p.Oficinadepartamentos)
                .HasForeignKey(d => d.Secuencialdepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINADEPARTAMENTO_R02");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Oficinadepartamentos)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OFICINADEPARTAMENTO_R01");
        });

        modelBuilder.Entity<Oficinapdum>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("OFICINAPDA", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => new { e.Secuencialoficina, e.Secuencialpda }, "IX_OFICINAPDA")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Secuencialpda).HasColumnName("SECUENCIALPDA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Oficinapda)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINAPDA_OFICINA");

            entity.HasOne(d => d.SecuencialpdaNavigation).WithMany(p => p.Oficinapda)
                .HasForeignKey(d => d.Secuencialpda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINAPDA_PDA");
        });

        modelBuilder.Entity<Oficinapuntoventum>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("OFICINAPUNTOVENTA", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => e.Secuencialoficina, "IX_OFICINAPUNTOVENTA").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Oficinapuntoventa)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINAPUNTOVENTA_OFICINA");
        });

        modelBuilder.Entity<Oficinazona>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("OFICINAZONA", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => e.Secuencialoficina, "IX_OFICINAZONA")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => e.Secuencialzona, "IX_OFICINAZONA_1").HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");
            entity.Property(e => e.Secuencialzona).HasColumnName("SECUENCIALZONA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithOne(p => p.Oficinazona)
                .HasForeignKey<Oficinazona>(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINAZONA_OFICINA");

            entity.HasOne(d => d.SecuencialzonaNavigation).WithMany(p => p.Oficinazonas)
                .HasForeignKey(d => d.Secuencialzona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OFICINAZONA_ZONA");
        });

        modelBuilder.Entity<Padredivision>(entity =>
        {
            entity.HasKey(e => e.Secuencialdivision);

            entity.ToTable("PADREDIVISION", "FBS_GENERALES");

            entity.Property(e => e.Secuencialdivision)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALDIVISION");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdivisionpadre).HasColumnName("SECUENCIALDIVISIONPADRE");

            entity.HasOne(d => d.SecuencialdivisionNavigation).WithOne(p => p.PadredivisionSecuencialdivisionNavigation)
                .HasForeignKey<Padredivision>(d => d.Secuencialdivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PADREDIVISION_DIVISION");

            entity.HasOne(d => d.SecuencialdivisionpadreNavigation).WithMany(p => p.PadredivisionSecuencialdivisionpadreNavigations)
                .HasForeignKey(d => d.Secuencialdivisionpadre)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PADREDIVISION_DIVISION1");
        });

        modelBuilder.Entity<Pai>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PAIS_PK");

            entity.ToTable("PAIS", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(50)
                .HasColumnName("NACIONALIDAD");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialtipodivisionpolitica).HasColumnName("SECUENCIALTIPODIVISIONPOLITICA");

            entity.HasOne(d => d.SecuencialtipodivisionpoliticaNavigation).WithMany(p => p.Pais)
                .HasForeignKey(d => d.Secuencialtipodivisionpolitica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PAIS_R01");
        });

        modelBuilder.Entity<Pdum>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("PK_PDA_1");

            entity.ToTable("PDA", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<PersonaResponsable>(entity =>
        {
            entity.HasKey(e => e.Secuencialpersona);

            entity.ToTable("PERSONA_RESPONSABLE", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialpersona)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALPERSONA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialoficinadepartamento).HasColumnName("SECUENCIALOFICINADEPARTAMENTO");

            entity.HasOne(d => d.SecuencialoficinadepartamentoNavigation).WithMany(p => p.PersonaResponsables)
                .HasForeignKey(d => d.Secuencialoficinadepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PERSONA_RESPONSABLE_OFICINADEPARTAMENTO");
        });

        modelBuilder.Entity<Plantillahtml>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("PLANTILLAHTML", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Plantilla).HasColumnName("PLANTILLA");
        });

        modelBuilder.Entity<Productomicrofactoring>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("PRODUCTOMICROFACTORING", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<PuntodeventaDepartamento>(entity =>
        {
            entity.HasKey(e => e.Secuencialoficinpuntoventa);

            entity.ToTable("PUNTODEVENTA_DEPARTAMENTO", "FBS_ORGANIZACIONES");

            entity.HasIndex(e => new { e.Secuencialoficinpuntoventa, e.Secuencialdepartamento }, "IX_PUNTODEVENTA_DEPARTAMENTO")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencialoficinpuntoventa)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALOFICINPUNTOVENTA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialdepartamento).HasColumnName("SECUENCIALDEPARTAMENTO");

            entity.HasOne(d => d.SecuencialdepartamentoNavigation).WithMany(p => p.PuntodeventaDepartamentos)
                .HasForeignKey(d => d.Secuencialdepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PUNTODEVENTA_DEPARTAMENTO_DEPARTAMENTO");

            entity.HasOne(d => d.SecuencialoficinpuntoventaNavigation).WithOne(p => p.PuntodeventaDepartamento)
                .HasForeignKey<PuntodeventaDepartamento>(d => d.Secuencialoficinpuntoventa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PUNTODEVENTA_DEPARTAMENTO_OFICINAPUNTOVENTA");
        });

        modelBuilder.Entity<Semillaidentity>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SEMILLAIDENTITY", "FBS_GENERALES");

            entity.Property(e => e.Esquema)
                .HasMaxLength(50)
                .HasColumnName("ESQUEMA");
            entity.Property(e => e.Fullname)
                .HasMaxLength(100)
                .HasColumnName("FULLNAME");
            entity.Property(e => e.Reestableceidentity)
                .HasMaxLength(500)
                .HasColumnName("REESTABLECEIDENTITY");
            entity.Property(e => e.Semilla).HasColumnName("SEMILLA");
            entity.Property(e => e.Tabla)
                .HasMaxLength(50)
                .HasColumnName("TABLA");
        });

        modelBuilder.Entity<Serviciosinreplica>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("SERVICIOSINREPLICA", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(500)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Solicitudactivobaja>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("SOLICITUDACTIVOBAJA", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigoestsolicitudactivobaja)
                .HasMaxLength(10)
                .HasColumnName("CODIGOESTSOLICITUDACTIVOBAJA");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Comentariobaja)
                .HasMaxLength(100)
                .HasColumnName("COMENTARIOBAJA");
            entity.Property(e => e.Eseventual).HasColumnName("ESEVENTUAL");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Secuencialmotivobaja).HasColumnName("SECUENCIALMOTIVOBAJA");
            entity.Property(e => e.Secuencialoficina).HasColumnName("SECUENCIALOFICINA");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Solicitudactivobajas)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJA_ACTIVO");

            entity.HasOne(d => d.SecuencialmotivobajaNavigation).WithMany(p => p.Solicitudactivobajas)
                .HasForeignKey(d => d.Secuencialmotivobaja)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJA_MOTIVO_ACTIVOBAJA");

            entity.HasOne(d => d.SecuencialoficinaNavigation).WithMany(p => p.Solicitudactivobajas)
                .HasForeignKey(d => d.Secuencialoficina)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJA_OFICINA");
        });

        modelBuilder.Entity<SolicitudactivobajaCompcausal>(entity =>
        {
            entity.HasKey(e => e.Secuencialactivobaja);

            entity.ToTable("SOLICITUDACTIVOBAJA_COMPCAUSAL", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencialactivobaja)
                .ValueGeneratedNever()
                .HasColumnName("SECUENCIALACTIVOBAJA");
            entity.Property(e => e.Secuencialcomponentecausal).HasColumnName("SECUENCIALCOMPONENTECAUSAL");

            entity.HasOne(d => d.SecuencialactivobajaNavigation).WithOne(p => p.SolicitudactivobajaCompcausal)
                .HasForeignKey<SolicitudactivobajaCompcausal>(d => d.Secuencialactivobaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJA_COMPCAUSAL_SOLICITUDACTIVOBAJA");
        });

        modelBuilder.Entity<Solicitudactivobajacambioest>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("SOLICITUDACTIVOBAJACAMBIOEST", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigoestsolicitudactivobaja)
                .HasMaxLength(10)
                .HasColumnName("CODIGOESTSOLICITUDACTIVOBAJA");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Secuencialsolicitudactivobaja).HasColumnName("SECUENCIALSOLICITUDACTIVOBAJA");

            entity.HasOne(d => d.SecuencialsolicitudactivobajaNavigation).WithMany(p => p.Solicitudactivobajacambioests)
                .HasForeignKey(d => d.Secuencialsolicitudactivobaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJACAMBIOEST_SOLICITUDACTIVOBAJA");
        });

        modelBuilder.Entity<Solicitudactivobajalote>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("SOLICITUDACTIVOBAJALOTE", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Secuencialactivobajalote).HasColumnName("SECUENCIALACTIVOBAJALOTE");
            entity.Property(e => e.Secuencialsolicitudactivobaja).HasColumnName("SECUENCIALSOLICITUDACTIVOBAJA");

            entity.HasOne(d => d.SecuencialactivobajaloteNavigation).WithMany(p => p.Solicitudactivobajalotes)
                .HasForeignKey(d => d.Secuencialactivobajalote)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJALOTE_ACTIVOBAJALOTE");

            entity.HasOne(d => d.SecuencialsolicitudactivobajaNavigation).WithMany(p => p.Solicitudactivobajalotes)
                .HasForeignKey(d => d.Secuencialsolicitudactivobaja)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SOLICITUDACTIVOBAJALOTE_SOLICITUDACTIVOBAJA");
        });

        modelBuilder.Entity<Storeprocedure>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("STOREPROCEDURE", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Sentenciasql)
                .HasMaxLength(500)
                .HasColumnName("SENTENCIASQL");
        });

        modelBuilder.Entity<Tipoarea>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("TIPOAREA", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Siglas)
                .HasMaxLength(6)
                .IsFixedLength()
                .HasColumnName("SIGLAS");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.Tipoareas)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TIPOAREA_EMPRESA");
        });

        modelBuilder.Entity<Tipobanco>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("TIPOBANCO_PK");

            entity.ToTable("TIPOBANCO", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Tipocaracteristica>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("TIPOCARACTERISTICA", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Tipocorreo>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("TIPOCORREO", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("CODIGO");
            entity.Property(e => e.Esprincipal).HasColumnName("ESPRINCIPAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Tipodivision>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("TIPODIVISION_PK");

            entity.ToTable("TIPODIVISION", "FBS_GENERALES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<TipodivisionEmpresa>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("TIPODIVISION_EMPRESA_PK");

            entity.ToTable("TIPODIVISION_EMPRESA", "FBS_GENERALES");

            entity.HasIndex(e => new { e.Secuencialtipodivision, e.Secuencialempresa }, "TIPODIVISION_EMPRESA_I01")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secuencialempresa).HasColumnName("SECUENCIALEMPRESA");
            entity.Property(e => e.Secuencialtipodivision).HasColumnName("SECUENCIALTIPODIVISION");

            entity.HasOne(d => d.SecuencialempresaNavigation).WithMany(p => p.TipodivisionEmpresas)
                .HasForeignKey(d => d.Secuencialempresa)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TIPODIVISION_EMPRESA_R02");

            entity.HasOne(d => d.SecuencialtipodivisionNavigation).WithMany(p => p.TipodivisionEmpresas)
                .HasForeignKey(d => d.Secuencialtipodivision)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TIPODIVISION_EMPRESA_R01");
        });

        modelBuilder.Entity<Tipogarantiacnb>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PK_GARANTIAHIPOTECARIACNBS");

            entity.ToTable("TIPOGARANTIACNBS", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(6)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Eshipotecaria).HasColumnName("ESHIPOTECARIA");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Tipoindustrium>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("TIPOINDUSTRIA", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Tipotelefono>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("TIPOTELEFONO_PK");

            entity.ToTable("TIPOTELEFONO", "FBS_GENERALES");

            entity.Property(e => e.Codigo)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("CODIGO");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Traslado>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("TRASLADO_PK");

            entity.ToTable("TRASLADO", "FBS_ACTIVOSFIJOS");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Codigoestadotraslado)
                .HasMaxLength(30)
                .HasColumnName("CODIGOESTADOTRASLADO");
            entity.Property(e => e.Codigousuario)
                .HasMaxLength(20)
                .HasColumnName("CODIGOUSUARIO");
            entity.Property(e => e.Concepto)
                .HasMaxLength(300)
                .HasColumnName("CONCEPTO");
            entity.Property(e => e.Fechamaquina)
                .HasColumnType("datetime")
                .HasColumnName("FECHAMAQUINA");
            entity.Property(e => e.Fechasistema)
                .HasColumnType("datetime")
                .HasColumnName("FECHASISTEMA");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
        });

        modelBuilder.Entity<Trasladodetalle>(entity =>
        {
            entity.HasKey(e => e.Secuencial).HasName("TRASLADODETALLE_PK");

            entity.ToTable("TRASLADODETALLE", "FBS_ACTIVOSFIJOS");

            entity.HasIndex(e => e.Secuencialtraslado, "TRASLADODETALLE_I01").HasFillFactor(80);

            entity.HasIndex(e => new { e.Secuencialtraslado, e.Secuencialactivo }, "TRASLADODETALLE_I02")
                .IsUnique()
                .HasFillFactor(80);

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Secoficinadepartamentodestino).HasColumnName("SECOFICINADEPARTAMENTODESTINO");
            entity.Property(e => e.Secoficinadepartamentoorigen).HasColumnName("SECOFICINADEPARTAMENTOORIGEN");
            entity.Property(e => e.Secpersonaresponsabledestino).HasColumnName("SECPERSONARESPONSABLEDESTINO");
            entity.Property(e => e.Secpersonaresponsableorigen).HasColumnName("SECPERSONARESPONSABLEORIGEN");
            entity.Property(e => e.Secuencialactivo).HasColumnName("SECUENCIALACTIVO");
            entity.Property(e => e.Secuencialtraslado).HasColumnName("SECUENCIALTRASLADO");

            entity.HasOne(d => d.SecoficinadepartamentodestinoNavigation).WithMany(p => p.TrasladodetalleSecoficinadepartamentodestinoNavigations)
                .HasForeignKey(d => d.Secoficinadepartamentodestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TRASLADODETALLE_DEPARTAMENTO");

            entity.HasOne(d => d.SecoficinadepartamentoorigenNavigation).WithMany(p => p.TrasladodetalleSecoficinadepartamentoorigenNavigations)
                .HasForeignKey(d => d.Secoficinadepartamentoorigen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TRASLADODETALLE_DEPARTAMENTO1");

            entity.HasOne(d => d.SecuencialactivoNavigation).WithMany(p => p.Trasladodetalles)
                .HasForeignKey(d => d.Secuencialactivo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TRASLADODETALLE_R02");

            entity.HasOne(d => d.SecuencialtrasladoNavigation).WithMany(p => p.Trasladodetalles)
                .HasForeignKey(d => d.Secuencialtraslado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("TRASLADODETALLE_R01");
        });

        modelBuilder.Entity<Zona>(entity =>
        {
            entity.HasKey(e => e.Secuencial);

            entity.ToTable("ZONA", "FBS_ORGANIZACIONES");

            entity.Property(e => e.Secuencial).HasColumnName("SECUENCIAL");
            entity.Property(e => e.Estaactivo).HasColumnName("ESTAACTIVO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Numeroverificador).HasColumnName("NUMEROVERIFICADOR");
            entity.Property(e => e.Siglas)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("SIGLAS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
