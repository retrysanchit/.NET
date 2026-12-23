class RelationshipException(bool isMutual)
    : Exception(isMutual ? "Yes, we can be in a relationship." : "No, we can't be in a relationship.");

class CustomException
{
    static void Main()
    {
        bool doYouLoveHer = true;
        bool doesSheLoveYou = false;

        try
        {
            Console.WriteLine("Can we be in a relationship?");
            throw new RelationshipException(doYouLoveHer && doesSheLoveYou);
        }
        catch (RelationshipException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}