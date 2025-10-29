using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;//.mp3 .mp4 .wav
namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mostrar();
            
        }
        static void Mostrar()
        {
            // atring [] Vacaciones = new string[3];
            string[] Vcanciones = { "A Puro Dolor.mp3", "Agua Marina.mp3", "ACDC.mp3" };
            for (int i = 0; i < Vcanciones.Length; i++)
            {
                Console.WriteLine(Vcanciones[i]);
                AudioFileReader MiCancion = new AudioFileReader(Vcanciones[i]);
                WaveOutEvent emuladorReproductor = new WaveOutEvent();
                emuladorReproductor.Init(MiCancion);
                emuladorReproductor.Play();
                Console.ReadKey();
                emuladorReproductor.Stop();
            }
        }


    }
}
