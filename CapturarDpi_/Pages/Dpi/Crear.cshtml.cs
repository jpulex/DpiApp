using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace CapturarDpi_.Pages.Dpi;

public class CrearModel : PageModel
{
    private readonly IConfiguration _config;

    public CrearModel(IConfiguration config)
    {
        _config = config;
    }

    [BindProperty]
    public Persona Form { get; set; } = new();

    [BindProperty]
    public IFormFile? Foto { get; set; }

    public string? Mensaje { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var cs = _config.GetConnectionString("Default");

        string? fotoRuta = null;

        //Guardar
        if (Foto != null && Foto.Length > 0)
        {
            var ext = Path.GetExtension(Foto.FileName).ToLower();

            var permitidas = new[] { ".jpg", ".jpeg", ".png" };

            if (!permitidas.Contains(ext))
            {
                Mensaje = "Formato no permitido";
                return Page();
            }

            var fileName = $"{Form.Dpi}_{Guid.NewGuid()}{ext}";

            var carpeta = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "dpi"
            );

            Directory.CreateDirectory(carpeta);

            var rutaFisica = Path.Combine(carpeta, fileName);

            using var stream = System.IO.File.Create(rutaFisica);
            await Foto.CopyToAsync(stream);

            fotoRuta = "/uploads/dpi/" + fileName;
        }

        // Insert 

        var sql = @"INSERT INTO PersonaDpi
                    (Dpi,Nombres,Apellidos,FechaNacimiento,Direccion,FotoRuta)
                    VALUES
                    (@Dpi,@Nombres,@Apellidos,@Fecha,@Dir,@Foto)";

        using SqlConnection con = new(cs);
        await con.OpenAsync();

        using SqlCommand cmd = new(sql, con);

        cmd.Parameters.AddWithValue("@Dpi", Form.Dpi);
        cmd.Parameters.AddWithValue("@Nombres", Form.Nombres);
        cmd.Parameters.AddWithValue("@Apellidos", Form.Apellidos);
        cmd.Parameters.AddWithValue("@Fecha", (object?)Form.FechaNacimiento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Dir", (object?)Form.Direccion ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Foto", (object?)fotoRuta ?? DBNull.Value);

        await cmd.ExecuteNonQueryAsync();

        Mensaje = "Guardado correctamente";

        Form = new();
        Foto = null;

        return Page();
    }

    public class Persona
    {
        [Required]
        public string Dpi { get; set; } = "";

        [Required]
        public string Nombres { get; set; } = "";

        [Required]
        public string Apellidos { get; set; } = "";

        public DateTime? FechaNacimiento { get; set; }

        public string? Direccion { get; set; }
    }
}
