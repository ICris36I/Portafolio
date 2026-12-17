public class BeneficiosEmpresa {
    private String rutTrabajador;
    private int prestamo;
    private int estudios;

    public BeneficiosEmpresa(){

    }
    public BeneficiosEmpresa(String rutTrabajador, int prestamo, int estudios) {
        this.rutTrabajador = rutTrabajador;
        this.prestamo = prestamo;
        this.estudios = estudios;
    }

    public void setRutTrabajador(String rutTrabajador) {
        this.rutTrabajador = rutTrabajador;
    }

    public String getRutTrabajador() {
        return rutTrabajador;
    }

    public void setPrestamo(int prestamo) {
        this.prestamo = prestamo;
    }

    public int getPrestamo() {
        return prestamo;
    }

    public void setEstudios(int estudios) {
        this.estudios = estudios;
    }

    public int getEstudios() {
        return estudios;
    }
    public int caclcularBenef(){
        return estudios-prestamo;
    }
}
