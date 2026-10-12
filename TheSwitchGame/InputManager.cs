using Microsoft.Xna.Framework.Input;

namespace TheSwitchGame
{
    public class InputManager
    {
        private KeyboardState _current, _previous;

        public void Update()
        {
            _previous = _current;
            _current = Keyboard.GetState();
        }

        public bool IsDown(Keys key) => _current.IsKeyDown(key);
        public bool WasPressed(Keys key) => _current.IsKeyDown(key) && _previous.IsKeyUp(key);
    }
}