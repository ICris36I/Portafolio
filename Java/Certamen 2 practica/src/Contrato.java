public class Contrato {
    private String rutTrabajador;
    private short horasTrabajadas;
    protected float sueldoFinal;

    public Contrato (){

    }
    public Contrato(String rutTrabajador, short horasTrabajadas, float sueldoFinal) {
        this.rutTrabajador = rutTrabajador;
        this.horasTrabajadas = horasTrabajadas;
        this.sueldoFinal = sueldoFinal;
    }

    public void setRutTrabajador(String rutTrabajador) {
        this.rutTrabajador = rutTrabajador;
    }

    public String getRutTrabajador() {
        return rutTrabajador;
    }

    public void setHorasTrabajadas(short horasTrabajadas) {
        this.horasTrabajadas = horasTrabajadas;
    }

    public short getHorasTrabajadas() {
        return horasTrabajadas;
    }

    public void setSueldoFinal(float sueldoFinal) {
        this.sueldoFinal = sueldoFinal;
    }

    public float getSueldoFinal() {
        return sueldoFinal;
    }

    public float calcularSueldo(Trabajador t, BeneficiosEmpresa b){
        this.sueldoFinal=t.getSueldoBase()+t.calcularBonificacion()+b.caclcularBenef();
        return this.sueldoFinal;
    }
}
