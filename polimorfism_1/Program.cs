ImageProsessor imageProsessor = new ImageProsessor();

imageProsessor.Resize(-30);
imageProsessor.Resize(100);
imageProsessor.Resize(20);
imageProsessor.Resize(300);
imageProsessor.Resize(20, 40);
imageProsessor.Resize("F4");

class ImageProsessor
{
    public void Resize(int persen)
    {
        if (persen <= 0)
        {
            Console.WriteLine("Error!! Persentase tidak boleh nol atau negatif");
        }
        else if (persen < 100)
        {
            Console.WriteLine($"Mengecilkan gambar sebesar {persen}%");
        }
        else if (persen > 100)
        {
            Console.WriteLine($"Memperbesar gambar sebesar {persen}%");
        }
        else
        {
            Console.WriteLine("Ukuran tetap (100%) tidak ada perubahan");
        }
    }

    public void Resize(int lebar, int tinggi)
    {
        Console.WriteLine($"Mengubah ukuran gambar mejadi {lebar}px X {tinggi}px");
    }

    public void Resize(string ukuranKertas)
    {
        Console.WriteLine($"Menyesuaikan ke format kertas {ukuranKertas}");
    }
}