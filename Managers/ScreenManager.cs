using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using FinalProject.Screens;

namespace FinalProject.Managers
{
    public class ScreenManager
    {
        private static ScreenManager _instance;
        public static ScreenManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new ScreenManager();
                return _instance;
            }
        }

        private GameScreen _currentScreen;
        private ContentManager _content;

        public void Initialize() { }

        public void LoadContent(ContentManager content)
        {
            _content = content;
        }

        public void ChangeScreen(GameScreen newScreen)
        {
            if (_currentScreen != null)
            {
                _currentScreen.UnloadContent();
            }

            _currentScreen = newScreen;
            _currentScreen.Initialize();
            _currentScreen.LoadContent(_content);
        }

        public void Update(GameTime gameTime)
        {
            if (_currentScreen != null)
            {
                _currentScreen.Update(gameTime);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (_currentScreen != null)
            {
                _currentScreen.Draw(spriteBatch);
            }
        }
    }
}