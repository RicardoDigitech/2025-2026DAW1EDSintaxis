using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAW_1_ED_Sintaxis
{
    public partial class Form1 : Form
    {
        //private int contadorGlobal = 0;
        private int numeroIntentos = 0;
        private Random generador = new Random();

        public Form1()
        {
            InitializeComponent();

            numeroIntentos++;
            int numero = generador.Next(0, 99);
            lblEdad.Text = Convert.ToString(numero);

            /*
            // VARIABLES ENTERAS
            short numerosCortos;
            int numeros;
            long numerosLargos;

            numerosCortos = 0;
            numeros = 0;
            numerosLargos = 0;

            // VARIABLES REALES
            float numeroDecimal1;
            double numeroDecimal2;

            numeroDecimal1 = 0.0f;
            numeroDecimal2 = 0.0;

            // VARIABLES CHAR
            char letra;

            letra = 'A';

            // VARIABLES LÓGICAS
            bool logica;

            logica = true;
            logica = false;

            // VARIABLES TEXTO
            String textoJava; // JAVA
            string textoCSharp; // C#

            textoJava = "Java";
            textoCSharp = "CSharp";

            // CONVERSIONES
            string textoNumerico = "123";
            int numeroNumerico =
                Convert.ToInt32(textoNumerico);

            int numeroSinDecimales = 123;
            float numeroConvertido = numeroSinDecimales;

            char letrita = 'A';
            int numeroLetra = letrita;

            float numero1 = 15f;
            int numero2 = (int)numero1;

            // OPERADORES ARITMÉTICOS
            float suma = numero1 + numero2;
            float resta = numero1 - numero2;
            float multiplicacion = numero1 * numero2;
            float division = numero1 / numero2;
            float modulo = numero1 % numero2;

            // OPERADORES RELACIONALES
            bool menor = numero1 < numero2;
            bool mayor = numero1 > numero2;
            bool menorIgual = numero1 <= numero2;
            bool mayorIgual = numero1 >= numero2;
            bool igual = numero1 == numero2;
            bool distinto = numero1 != numero2;

            // OPERADORES LÓGICOS
            bool and = true && true;
            bool or = true || false;
            bool negacion = !true;

            // CONDICIONALES

            // IF
            if (numero1 < numero2)
            {
                MessageBox.Show("Hola");
            }

            // IF ELSE
            if (numero1 < numero2)
            {
                MessageBox.Show("Hola");
            }
            else
            {
                MessageBox.Show("Adios");
            }

            // IF ELSE IF
            if (numero1 < numero2)
            {
                MessageBox.Show("Hola");
            }
            else if (numero2 < numero1)
            {
                MessageBox.Show("Adios");
            }
            else
            {
                MessageBox.Show("---");
            }

            // SWITCH
            switch (numero1)
            {
                case -1:
                    MessageBox.Show("---");
                    break;
                case 1:
                    MessageBox.Show("+++");
                    break;
                case 300:
                    MessageBox.Show("???");
                    break;
                case 83475893:
                    MessageBox.Show("!!!");
                    break;
                case 100:
                case 200:
                case 900:
                    MessageBox.Show("···");
                    break;
                default:
                    MessageBox.Show("///");
                    break;
            }

            // BUCLES

            // WHILE
            while (numero1 < numero2)
            {
                MessageBox.Show("ªªª");
            }

            // DO WHILE
            do
            {
                MessageBox.Show("ººº");
            } while (numero1 < numero2);

            // FOR
            for (int i = 0; i < 10; i++)
            {
                MessageBox.Show("()()()");
            }
            */
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnCorrecto_Click(object sender, EventArgs e)
        {
            MessageBox.Show("He necesitado estos intentos: " +
                numeroIntentos);
        }

        private void btnIncorrecto_Click(object sender, EventArgs e)
        {
            numeroIntentos++;
            int numero = generador.Next(0, 99);
            lblEdad.Text = Convert.ToString(numero);
        }
    }
}
