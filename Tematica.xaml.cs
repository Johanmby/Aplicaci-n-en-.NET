namespace ParcialCorte;

public partial class Tematica : TabbedPage
{
    public List<ImagenInfo> Imagenes { get; set; }

    public Tematica()
    {
        InitializeComponent();

        Imagenes = new List<ImagenInfo>
        {
            new ImagenInfo { Titulo = ".NET MAUI", Imagen = "maui.jpg" },
            new ImagenInfo { Titulo = "Flutter", Imagen = "flutter.jpg" },
            new ImagenInfo { Titulo = "React Native", Imagen = "react.jpg" },
            new ImagenInfo { Titulo = "Xamarin", Imagen = "xamarin.jpg" }
        };

        BindingContext = this;
    }

    public class ImagenInfo
    {
        public string Titulo { get; set; } = string.Empty;
        public string Imagen { get; set; } = string.Empty;
    }
}
