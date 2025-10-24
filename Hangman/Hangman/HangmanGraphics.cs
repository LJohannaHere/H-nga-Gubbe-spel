// KRAV #5:
// 1: Enumerable & Enumerator
// 2: Används för utskrift av den hängande gubben, ett steg i taget vid behov.
// GetEnumerator() kallas på i IPlayer så varje spelare har en egen gubbe att hänga.
// 3: Detta för att separera tillstånden för spelanas gubbar och för att lätt kunna 
// iterera över dem.
class HangManGraphics : IEnumerable<string>
{
    private readonly List<string> stages = new List<string>
    {
       """
        
        
        
        
        
        
        
        
        
        
        
         
       ============
       """,
       """
  



       
     
     
     
     
        ______
       |       \
       |        \
       ============
       """,
        """
      
      
       I             
       I         
       I             
       I           
       I           
       I
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I
       I
       I   
       I
       I
       I
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   
       I  / 
       I/     
       I     
       I     
       I     
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  / 
       I/     
       I     
       I             
       I
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  /   (o_o)
       I/     
       I     
       I       
       I     
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  /   (o_o)
       I/       I
       I        I
       I        I
       I     
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  /   (o_o)
       I/       I
       I      / I
       I        I
       I     
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  /   (u_u)
       I/       I
       I      / I \
       I        I   
       I
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  /   (-_-)
       I/       I
       I      / I \
       I        I
       I      -/
       I
       I______
       |       \
       |        \
       ============
       """,
        """
       
       __________
       I    /   I
       I  /   (x_x)
       I/       I
       I      / I \
       I        I
       I      -/ \-
       I
       I______
       |       \
       |        \
       ============
       """,
    };
    public IEnumerator<string> GetEnumerator() => new HangmanEnumerator(stages);
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

}

class HangmanEnumerator : IEnumerator<string>
{
    private List<string> stages;
    private int position = -1;

    public HangmanEnumerator(List<string> stages)
    {
        this.stages = stages;
    }
    public string Current => stages[position];
    object System.Collections.IEnumerator.Current => Current;

    public bool MoveNext()
    {
        position++;
        return position < stages.Count;
    }
    public void Reset() => position = -1;
    public void Dispose() { }
}