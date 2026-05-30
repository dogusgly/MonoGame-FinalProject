using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using FinalProject.Managers;

namespace FinalProject.Screens
{
    public class GameOverScreen : GameScreen
    {
        public override void Update(GameTime gameTime)
        {
            KeyboardState state = Keyboard.GetState();

            
            if (state.IsKeyDown(Keys.R))
            {
                ScreenManager.Instance.ChangeScreen(new GameplayScreen());
            }
            
           
            if (state.IsKeyDown(Keys.Escape))
            {
                ScreenManager.Instance.ChangeScreen(new MenuScreen());
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            
            spriteBatch.GraphicsDevice.Clear(Color.DimGray);
        }
    }
}