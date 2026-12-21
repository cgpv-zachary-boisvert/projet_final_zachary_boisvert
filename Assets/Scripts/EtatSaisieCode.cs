/** Machine a état fait avec les notes de cours **/

namespace EtatsCadenas
{
    public class EtatSaisieCode : EtatCadenas
    {
        /// <summary>
        /// Ouvre l'interface et bloque la caméra et le déplacement.
        /// </summary>
        public override void OnEntrer(Cadenas cadenas)
        {
            cadenas.canvasCadenas.SetActive(true);
            cadenas.OuvrirInterface();

            cadenas.scriptCamera.enabled = false;
            cadenas.scriptDeplacement.enabled = false;
        }

        /// <summary>
        /// Passe à l'état déverrouillé si le code est bon, ou revient à l'état verrouillé si le joueur ferme.
        /// </summary>
        public override EtatCadenas OnExecuter(Cadenas cadenas)
        {
            if (cadenas.CodeCorrect)
            {
                return new EtatDeverrouille();
            }

            if (cadenas.FermetureDemandee)
            {
                return new EtatVerrouille();
            }

            return this;
        }

        /// <summary>
        /// Ferme l'interface et réactive la caméra et le déplacement.
        /// </summary>
        public override void OnSortir(Cadenas cadenas)
        {
            cadenas.canvasCadenas.SetActive(false);
            cadenas.FermerInterface();

            cadenas.scriptCamera.enabled = true;
            cadenas.scriptDeplacement.enabled = true;
        }
    }
}