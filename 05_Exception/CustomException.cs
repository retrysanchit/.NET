using System;

class IsTherePyaarWaar(bool relation) : Exception
{
  public IsTherePyaarWaar() : base(relation) { }
}

class CustomException
{
  static void Main()
  {
    bool DoYouHaveFeelingForHer = true;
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