/** Machine a état fait avec les notes de cours **/
namespace EtatsCadenas
{
    public abstract class EtatCadenas
    {
        /// <summary>
        /// Actions effectuées à l'entrée dans l'état.
        /// </summary>
        public virtual void OnEntrer(Cadenas cadenas)
        {
        }

        /// <summary>
        /// Actions effectuées pendant l'état. Retourne le prochain état.
        /// </summary>
        public abstract EtatCadenas OnExecuter(Cadenas cadenas);

        /// <summary>
        /// Actions effectuées à la sortie de l'état.
        /// </summary>
        public virtual void OnSortir(Cadenas cadenas)
        {
        }
    }
}