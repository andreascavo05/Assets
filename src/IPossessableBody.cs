public interface IPossessableBody
{
    
    int DecayAmount { get; set; }
    void Possess();
    void Release();
    void Decay();
    void ApplyModifiers();
}
