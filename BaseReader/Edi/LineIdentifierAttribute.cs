using System;

namespace BaseReader.Edi
{
    public class LineIdentifierAttribute : Attribute
    {
        public int PositionIdentifier { get; set; }
        public int PositonLeght { get; set; }
        public string Name { get; set; }
        public string FileNumbers { get; set; }
        public int Acquirerid { get; set; }

        public LineIdentifierAttribute(int positionIdentifier, int positonLeght, int acquirerId, string name = null, string fileNumbers = null)
        {
            PositionIdentifier = positionIdentifier;
            PositonLeght = positonLeght;
            Acquirerid = acquirerId;
            Name = name;
            FileNumbers = fileNumbers;
        }
    }
}