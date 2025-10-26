using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tetris
{
    public class BlockQueue
    {
        private readonly Block[] blocks = new Block[]
        {
            new BlockI(),
            new BlockJ(),
            new BlockL(),
            new BlockO(),
            new BlockS(),
            new BlockT(),
            new BlockZ()
        };
        private readonly Random random = new Random();
        public Block NextBlock { get; private set; }
        public BlockQueue()
        {
            NextBlock = RandomBlock();
        }
        public void Reset()
        {
            NextBlock = RandomBlock();
        }

        public Block GetAndUpdate()
        {
            Block currentBlock = NextBlock;
            Block newBlock;

            do
            {
                newBlock = RandomBlock();
            } while (currentBlock.Id == newBlock.Id);

            NextBlock = newBlock;

            return currentBlock;
        }
        private Block RandomBlock()
        {
            return blocks[random.Next(blocks.Length)];
        }
    }
}
