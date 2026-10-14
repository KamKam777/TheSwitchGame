using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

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
        private List<Platform> _platforms;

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

            _platforms = new List<Platform>
            {
                new Platform(new Vector2(0, 700),   new Vector2(1280, 20), Color.Black),
                new Platform(new Vector2(300, 550), new Vector2(200, 20),  Color.Black),
                new Platform(new Vector2(600, 400), new Vector2(200, 20),  Color.Black),
            };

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
            _player.Update(dt, _input, _platforms);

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

            foreach (var p in _platforms) p.Draw(_spriteBatch, _pixel);

            _player.Draw(_spriteBatch, _pixel);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}