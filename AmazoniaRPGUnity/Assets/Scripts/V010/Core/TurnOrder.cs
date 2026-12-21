using System.Collections.Generic;
using System.Linq;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Ordem de turnos por velocidade (maior primeiro). Empates: o jogador age primeiro,
    /// depois a ordem de inserção (ordenação estável). Unidades derrotadas são puladas.
    /// </summary>
    public class TurnOrder
    {
        private readonly List<CombatUnit> _order;
        private int _index = -1;

        public int Round { get; private set; }
        public IReadOnlyList<CombatUnit> Order => _order;
        public CombatUnit Current => _index >= 0 && _index < _order.Count ? _order[_index] : null;

        public TurnOrder(IEnumerable<CombatUnit> units)
        {
            _order = units.Where(u => u != null)
                          .Select((u, i) => new { u, i })
                          .OrderByDescending(x => x.u.Speed)
                          .ThenBy(x => x.u.Side == CombatSide.Player ? 0 : 1)
                          .ThenBy(x => x.i)
                          .Select(x => x.u)
                          .ToList();
        }

        /// <summary>Avança para a próxima unidade viva. Retorna null se ninguém puder agir.</summary>
        public CombatUnit Next()
        {
            if (_order.Count == 0 || _order.All(u => !u.IsAlive)) return null;
            do
            {
                _index++;
                if (_index >= _order.Count) { _index = 0; Round++; }
                if (_index == 0 && Round == 0) Round = 1;
            } while (!_order[_index].IsAlive);
            return _order[_index];
        }
    }
}
