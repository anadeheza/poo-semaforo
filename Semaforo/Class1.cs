using System;

namespace Semaphore
{
	public class Semaforo
	{
		public string colorAct;
		public int tiempoTotal = 0;
		public int segundosEnColor = 0; // acumula segundos dentro del color actual 
        public string colorPreIntermitente; //para  volver al color correcto
        public bool intermitente;

		const int TiempoRojo = 30;
		const int TiempoVerde = 20;
		const int TiempoAmarillo = 2;
		const int TiempoRA = 2;

		public Semaforo(string color0)
		{
			colorAct = color0;
			tiempoTotal = 0;
			intermitente = false;
		}

		public void pasoDelTiempo(int segundos)
		{
            tiempoTotal += segundos;
			if (!intermitente)
			{
				segundosEnColor += segundos;
				while (true)
				{
					//guardamos temporalmente el tiempo del color actual
					int duracion = 0;
					if (colorAct == "Rojo")
					{
						duracion = TiempoRojo;
					}
					else if (colorAct == "Rojo + Amarillo")
					{
						duracion = TiempoRA;
					}
					else if (colorAct == "Verde")
					{
						duracion = TiempoVerde;
					}
					else if (colorAct == "Amarillo")
					{
						duracion = TiempoAmarillo;
					}
					else
					{
						break;
					}

                    if (segundosEnColor < duracion)
					{
						break;
					}

					segundosEnColor -= duracion;

					// avanzamoa al siguiente estado
					if (colorAct == "Rojo")
					{
						colorAct = "Rojo + Amarillo";
						segundosEnColor = 0;
					}
					else if (colorAct == "Rojo + Amarillo")
					{
						colorAct = "Verde";
                        segundosEnColor = 0;
                    }
                    else if (colorAct == "Verde")
					{
						colorAct = "Amarillo";
                        segundosEnColor = 0;
                    }
                    else if (colorAct == "Amarillo")
					{
						colorAct = "Rojo";
                        segundosEnColor = 0;
                    }
                }
			}
			else
			{
				segundosEnColor += segundos;
				while (segundosEnColor >= 1)
				{
					// alternar cada 1 segundo
					if (colorAct == "Amarillo")
					{
						colorAct = "Apagado";
                    }
                    else
					{
						colorAct = "Amarillo";
                    }
                    segundosEnColor --;
				}
			}
		}

		public void mostrarColor()
		{
			Console.WriteLine($"Color: {colorAct}");
		}

        public void ponerEnIntermitente()
        {
            if (!intermitente)
            {
                colorPreIntermitente = colorAct; //color actual (ej. "Rojo")
                colorAct = "Amarillo";
                segundosEnColor = 0;
                intermitente = true;
            }
        }

        public void sacarDeIntermitente()
        {
            if (intermitente)
            {
                colorAct = colorPreIntermitente; //recuperamos el color 
                segundosEnColor = 0;
                intermitente = false;
            }
        }

    }
}