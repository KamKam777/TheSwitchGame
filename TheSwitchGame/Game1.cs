using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace TheSwitchGame
{
    public class Game1 : Game
    {
        private const int VirtualWidth = 1280;
        private const int VirtualHeight = 720;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private InputManager _input;
        private Player _player;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            var mode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
            _graphics.PreferredBackBufferWidth = mode.Width;
            _graphics.PreferredBackBufferHeight = mode.Height;
            _graphics.HardwareModeSwitch = false; // borderless fullscreen
            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();

            _input = new InputManager();
            _player = new Player(new Vector2(100, 100));

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            _input.Update();
            if (_input.IsDown(Keys.Escape)) Exit();

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _player.Update(dt, _input, VirtualHeight);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // scale the 1280x720 "virtual screen" to fit the real one, centered
            int w = GraphicsDevice.PresentationParameters.BackBufferWidth;
            int h = GraphicsDevice.PresentationParameters.BackBufferHeight;
            float scale = Math.Min((float)w / VirtualWidth, (float)h / VirtualHeight);
            Matrix view = Matrix.CreateScale(scale) *
                Matrix.CreateTranslation((w - VirtualWidth * scale) / 2f,
                                         (h - VirtualHeight * scale) / 2f, 0);

            _spriteBatch.Begin(transformMatrix: view, samplerState: SamplerState.PointClamp);
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, VirtualWidth, VirtualHeight), Color.CornflowerBlue);
            _player.Draw(_spriteBatch, _pixel);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}