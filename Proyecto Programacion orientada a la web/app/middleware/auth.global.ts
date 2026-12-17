import Usuario from "~/pages/usuario.vue";

export default defineNuxtRouteMiddleware((to) => {
  const { loggedIn } = useUserSession();
  
  // protege las rutas que empiezan con /admin
  if (to.path.startsWith("/admin") && !loggedIn.value || Usuario.value?.rol ! == 'admin') {
    return navigateTo("/usuario");
  }
});