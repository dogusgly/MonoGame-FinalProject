using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FinalProject.Entities
{
    public class Enemy : GameObject
    {
        public Enemy(Vector2 position, float speed, GraphicsDevice graphicsDevice) 
            : base(position, speed)
        {
            
            Texture = new Texture2D(graphicsDevice, 40, 40);
            Color[] colorData = new Color[40 * 40];
            for (int i = 0; i < colorData.Length; i++) 
            {
                colorData[i] = Color.Red; 
            }
            Texture.SetData(colorData);
        }

       
        public void UpdateTowardsPlayer(GameTime gameTime, Vector2 playerPosition)
        {
            
            Vector2 direction = playerPosition - this.Position;

            if (direction != Vector2.Zero)
            {
                direction.Normalize(); 
            }

            
            Position += direction * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        
        public override void Update(GameTime gameTime) { }
    }
}