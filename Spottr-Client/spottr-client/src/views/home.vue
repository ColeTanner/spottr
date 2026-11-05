<template>
  <v-btn @click="handleClick">Press Me</v-btn>
  <h1 v-if="showMessage">Hello, World!</h1>
</template>``

<script lang="ts" setup>

  import { ref } from 'vue';

  const showMessage = ref(false);

  function handleClick() {
    showMessage.value = true;
    console.log('Button clicked!');
  }
</script>
