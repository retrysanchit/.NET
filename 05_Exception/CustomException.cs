class IsTherePyaarWaar(bool relation)
  : Exception(
    relation
    ? "Yes, we can come in a relationship."
    : "No, we cannot come in a relationship."
    )
{
  public bool Relation { get; } = relation;
}

class CustomException
{
  static void Main()
  {
    bool DoYouLoveHer = true;
    bool DoesSheLoveYou = false;

    try
    {
      bool relation = false;
      if (DoYouLoveHer || DoesSheLoveYou)
        relation = true;

      Console.WriteLine("Can we come in relationship?");
      throw new IsTherePyaarWaar(relation);

    }
    catch (Exception e)
    {
      Console.WriteLine(e.Message);
    }

  }
}