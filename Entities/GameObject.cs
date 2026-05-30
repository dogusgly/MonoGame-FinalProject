using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProject.Entities
{
    
    public abstract class GameObject
    {
        
        public Vector2 Position;
        
       
        public Vector2 Velocity;
        
       
        public float Speed;
        
        
        public Texture2D Texture;

        
        public int Width => Texture != null ? Texture.Width : 0;
        public int Height => Texture != null ? Texture.Height : 0;

       
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

        public GameObject(Vector2 position, float speed)
        {
            Position = position;
            Speed = speed;
        }

        
        public abstract void Update(GameTime gameTime);

        
        public virtual void Draw(SpriteBatch spriteBatch)
        {
            if (Texture != null)
            {
                spriteBatch.Draw(Texture, Position, Color.White);
            }
        }
    }
}