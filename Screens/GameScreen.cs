using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProject.Screens
{
    public abstract class GameScreen
    {
        protected ContentManager Content;

        public virtual void Initialize() { }
        
        public virtual void LoadContent(ContentManager content)
        {
            this.Content = content;
        }

        public virtual void UnloadContent() { }

        public abstract void Update(GameTime gameTime);
        public abstract void Draw(SpriteBatch spriteBatch);
    }
}