<script setup>
import { reactive, ref } from "vue";
import { useRouter } from "vue-router";
import { useAuthStore } from "../stores/auth";

const router = useRouter();
const auth = useAuthStore();

const form = reactive({
  fullName: "",
  email: "",
  password: "",
});

const loading = ref(false);
const errorMessage = ref("");

async function submit() {
  try {
    loading.value = true;
    errorMessage.value = "";
    await auth.register(form);
    router.push("/inicio");
  } catch (error) {
    errorMessage.value =
      error.response?.data?.message ||
      "Ocorreu um erro inesperado ao tentar criar a conta do usuário, aguarde alguns instantes e tente novamente.";
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div class="auth-page">
    <div class="auth-frame">
      <section class="auth-panel auth-panel--hero">
        <p class="eyebrow">Cadastro</p>
        <h1>Criar nova conta</h1>
        <p class="txt-default">
          Preencha seus dados para acessar o painel.
        </p>
        <p class="txt-default">
          <strong>Requisitos</strong>: senha com pelo menos 8 caracteres, letras maiúsculas, minúsculas e ao menos um número.
        </p>
      </section>

      <section class="auth-panel">
        <div class="section-heading">
          <span class="badge">Conta</span>
          <h2>Dados do usuário</h2>
        </div>

        <form class="form-grid" @submit.prevent="submit">
          <label>
            <span>Nome completo</span>
            <input v-model="form.fullName" type="text" placeholder="Seu nome" autocomplete="off" required />
          </label>

          <label>
            <span>E-mail</span>
            <input v-model="form.email" type="email" placeholder="seuemail@exemplo.com" autocomplete="off" required />
          </label>

          <label>
            <span>Senha</span>
            <input v-model="form.password" type="password" placeholder="Crie uma senha" autocomplete="new-password" required />
          </label>

          <p v-if="errorMessage" class="feedback feedback--error">
            {{ errorMessage }}
          </p>

          <button class="button" type="submit" :disabled="loading">
            {{ loading ? "Criando conta..." : "Criar conta" }}
          </button>
        </form>

        <span class="link-inline">
          <span class="txt-possui-conta">Já possui uma conta?</span>
          <RouterLink to="/login"> Fazer login</RouterLink>
        </span>
      </section>
    </div>
  </div>
</template>
