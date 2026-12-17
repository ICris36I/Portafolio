public class Trabajador {
    private String rut;
    private String nombre;
    private float sueldoBase;
    private byte annosServ;

    public Trabajador(){

    }
    public Trabajador(String rut, String nombre, float sueldoBase, byte annosServ) {
        this.rut = rut;
        this.nombre = nombre;
        this.sueldoBase = sueldoBase;
        this.annosServ = annosServ;
    }

    public void setRut(String rut) {
        this.rut = rut;
    }

    public String getRut() {
        return rut;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public String getNombre() {
        return nombre;
    }

    public void setSueldoBase(float sueldoBase) {
        this.sueldoBase = sueldoBase;
    }

    public float getSueldoBase() {
        return sueldoBase;
    }

    public void setAnnosServ(byte annosServ) {
        this.annosServ = annosServ;
    }

    public byte getAnnosServ() {
        return annosServ;
    }
    public float calcularBonificacion(){
        float bonif=sueldoBase*0.05f;
        if (annosServ>=5 && annosServ<=9){
            sueldoBase=sueldoBase+bonif;
        } else if (annosServ>=10 && annosServ<=14) {
            sueldoBase=sueldoBase+(bonif*2);
        } else if (annosServ>=15) {
            sueldoBase=sueldoBase+(bonif*3);
        }
        return sueldoBase;
    }
}
