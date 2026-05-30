using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FinalProject.Entities
{
    public class Player : GameObject
    {
       
        private float _animationTimer = 0f;
        private float _scaleX = 1f;
        private float _scaleY = 1f;

                private float _damageFlashTimer = 0f;
        private bool _isFlashing = false;
        
       
        private float _alphaValue = 1.0f;

        public Player(Vector2 position, float speed, GraphicsDevice graphicsDevice) 
            : base(position, speed)
        {
            Texture = new Texture2D(graphicsDevice, 50, 50);
            Color[] colorData = new Color[50 * 50];
            for (int i = 0; i < colorData.Length; i++) colorData[i] = Color.White;
            Texture.SetData(colorData);
        }

        public void TakeDamage()
        {
            _isFlashing = true;
            _damageFlashTimer = 0.5f;
        }

        public override void Update(GameTime gameTime)
        {
            Velocity = Vector2.Zero;
            KeyboardState state = Keyboard.GetState();

            if (state.IsKeyDown(Keys.W)) Velocity.Y = -1;
            if (state.IsKeyDown(Keys.S)) Velocity.Y = 1;
            if (state.IsKeyDown(Keys.A)) Velocity.X = -1;
            if (state.IsKeyDown(Keys.D)) Velocity.X = 1;

            if (Velocity != Vector2.Zero) Velocity.Normalize();

            Position += Velocity * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;

            // ANIMASYON 1: Nefes Alma Esnemesi
            _animationTimer += (float)gameTime.ElapsedGameTime.TotalSeconds * 8f;
            _scaleX = 1.0f + (float)Math.Sin(_animationTimer) * 0.05f;
            _scaleY = 1.0f - (float)Math.Sin(_animationTimer) * 0.05f;

            
            if (_isFlashing)
            {
                _damageFlashTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                
                
                if (((int)(_damageFlashTimer * 25)) % 2 == 0)
                {
                    _alphaValue = 0.2f; 
                }
                else
                {
                    _alphaValue = 1.0f; 
                }

                if (_damageFlashTimer <= 0f)
                {
                    _isFlashing = false;
                    _alphaValue = 1.0f; 
                }
            }

            if (Position.X < 0) Position.X = 0;
            if (Position.Y < 0) Position.Y = 0;
            if (Position.X > 1280 - Width) Position.X = 1280 - Width;
            if (Position.Y > 720 - Height) Position.Y = 720 - Height;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (Texture != null)
            {
                Vector2 origin = new Vector2(Texture.Width / 2f, Texture.Height / 2f);
                Vector2 drawPosition = Position + origin;

                
                Color finalColor = Color.White * _alphaValue;

                spriteBatch.Draw(
                    Texture, 
                    drawPosition, 
                    null, 
                    finalColor, 
                    0f, 
                    origin, 
                    new Vector2(_scaleX, _scaleY), 
                    SpriteEffects.None, 
                    0f
                );
            }
        }
    }
}