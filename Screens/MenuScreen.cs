using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using FinalProject.Managers;

namespace FinalProject.Screens
{
    public class MenuScreen : GameScreen
    {
        public override void Initialize()
        {
            base.Initialize();
        }

        public override void Update(GameTime gameTime)
        {
            
            KeyboardState keyboardState = Keyboard.GetState();

            
            if (keyboardState.IsKeyDown(Keys.Enter))
            {
                ScreenManager.Instance.ChangeScreen(new GameplayScreen());
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            
            spriteBatch.GraphicsDevice.Clear(Color.DarkRed);
        }
    }
}