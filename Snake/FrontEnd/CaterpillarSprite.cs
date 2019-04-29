using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Snake;

/* To-do:
 * - Find and add sprites(content) to ALL sprite classes.
 * - Figure out why FrontEnd can't use SnakeBackend properly
 * - Check what's missing for Game1
 * - Work on the sprite classes
 * */


namespace FrontEnd
{
    public class CaterpillarSprite : DrawableGameComponent
    {
        private Caterpillar caterpillar;

        private SpriteBatch spriteBatch;
        private Texture2D imageCaterpillar;
        private Game1 game;
               
        private Direction directionToTurn;
        public CaterpillarSprite(Game1 game) : base(game)
        {
            this.game = game;
            this.caterpillar = game.gs.Caterpillar;
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            imageCaterpillar = game.Content.Load<Texture2D>("snake");
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState state = Keyboard.GetState();
            if (state.IsKeyDown(Keys.Right) || state.IsKeyDown(Keys.Left) || state.IsKeyDown(Keys.Down) || state.IsKeyDown(Keys.Up))
            { }
                if (state.IsKeyDown(Keys.Right))
                {
                    directionToTurn=(Direction.RIGHT);
                }
                else if (state.IsKeyDown(Keys.Up))
                {
                    directionToTurn = (Direction.UP);
                }
                else if (state.IsKeyDown(Keys.Left))
                {
                    directionToTurn = (Direction.LEFT);
                }
                else if (state.IsKeyDown(Keys.Down))
                {
                    directionToTurn = (Direction.DOWN);
                } else if(this.caterpillar.UpdateDirection)
            {
                directionToTurn = this.caterpillar.Direction;
            }
            
            if (game.updateCounter % Game1.updateSpeed == 0)
            {
                this.handleKeyboard();
            }
                        
            base.Update(gameTime);
        }

        private void handleKeyboard() {            
             this.caterpillar.ChangeDirection(this.directionToTurn);            
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            foreach(Snake.Point p in this.caterpillar.points)
            {
                spriteBatch.Draw(imageCaterpillar, new Vector2(p.x*Game1.gridLength, this.caterpillar.grid.grid.GetLength(1) * Game1.gridLength - p.y*32 + Game1.scoreHeight), Color.White);

            }
            spriteBatch.End();
            base.Draw(gameTime);
        }

    }
}
