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
namespace FrontEnd
{
    public class GridSprite : DrawableGameComponent
    {
        public Grid grid;

        private SpriteBatch spriteBatch;
        private Game1 game;
        private Texture2D imageWall;
        private Texture2D imageNone;
        private Texture2D imageGrower;
        private Texture2D imageShrinker;

        private KeyboardState oldState;
        private int counter;
        private int threshold;

        public GridSprite(Game1 game) : base(game)
        {
            this.game = game;
            this.grid = game.gs.Grid;
        }

        public override void Initialize()
        {
            oldState = Keyboard.GetState();
            threshold = 6;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            imageNone = game.Content.Load<Texture2D>("empty");
            imageWall = game.Content.Load<Texture2D>("wall");
            imageGrower = game.Content.Load<Texture2D>("grower");
            imageShrinker = game.Content.Load<Texture2D>("shrinker");
            base.LoadContent();
        }

        public override void Update(GameTime gameTime)
        {
            //check keyboard input
            base.Update(gameTime);
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            for(int i = 0; i < grid.grid.GetLength(1); i++)
            {
                for (int j = 0; j < grid.grid.GetLength(0); j++)
                {
                    Texture2D t;
                    if (this.grid.grid[i, j] is Wall) t = imageWall;
                    else if (this.grid.grid[i, j] is CaterpillarGrower) t = imageGrower;
                    else if (this.grid.grid[i, j] is CaterpillarShrinker) t = imageShrinker;
                    else t = imageNone;

                    spriteBatch.Draw(t, new Vector2(32*i, 32*j), Color.White);
                }
            }
            
            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
