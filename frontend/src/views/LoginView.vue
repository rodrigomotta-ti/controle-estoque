<script setup>
import { reactive, ref } from "vue";
import { useRouter } from "vue-router";
import { useAuthStore } from "../stores/auth";

const router = useRouter();
const auth = useAuthStore();

const form = reactive({
  email: "",
  password: "",
});

const loading = ref(false);
const errorMessage = ref("");

async function submit() {
  try {
    loading.value = true;
    errorMessage.value = "";
    await auth.login(form);
    router.push("/inicio");
  } catch (error) {
    errorMessage.value =
      error.response?.data?.message ||
      error.message ||
      "Ocorreu um erro inesperado, aguarde alguns instantes e tente novamente.";
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div class="auth-page">
    <div class="auth-frame">
      <section class="auth-panel auth-panel--hero">
        <p class="eyebrow">Acesso</p>
        <h1 class="title-default">Sistema de Estoque</h1>
        <p class="txt-default">Gerencie produtos e faça movimentações em um único lugar.</p>
      </section>

      <section class="auth-panel">
        <div class="section-heading">
          <h2>Bem-vindo de volta</h2>
        </div>

        <form class="form-grid" @submit.prevent="submit">
          <label>
            <span>E-mail</span>
            <input v-model="form.email" type="email" placeholder="seuemail@exemplo.com" autocomplete="off" required />
          </label>

          <label>
            <span>Senha</span>
            <input v-model="form.password" type="password" placeholder="Sua senha" autocomplete="new-password" required />
          </label>

          <p v-if="errorMessage" class="feedback feedback--error">
            {{ errorMessage }}
          </p>

          <button class="button" type="submit" :disabled="loading">
            {{ loading ? "Entrando..." : "Entrar" }}
          </button>
        </form>

        <RouterLink class="link-inline" to="/register">
          Criar nova conta
        </RouterLink>
      </section>
    </div>
  </div>
</template>
