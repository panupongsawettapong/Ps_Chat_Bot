<template>
  <div class="card">
    <div class="card-header pb-0">
      <div class="col-12 text-end">
        <argon-button @click="showModal = true" color="dark" variant="gradient" type="button" class="btn btn-primary"
          data-toggle="modal" data-target="#exampleModal">
          <i class="fas fa-plus me-2"></i>
          Add New question
        </argon-button>
        <FormModal v-if="showModal" @done="handleModalDone" />
        <!--         <button type="button" class="btn btn-primary" data-toggle="modal" data-target="#exampleModal">
          Launch demo modal
        </button> -->
      </div>
      <h6>Authors table</h6>
    </div>
    <div class="card-body px-0 pt-0 pb-2">
      <div class="table-responsive p-0">
        <table class="table align-items-center mb-0">
          <thead>
            <tr>
              <th class="text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Author
              </th>
              <th class="text-uppercase text-secondary text-xxs font-weight-bolder opacity-7 ps-2">
                Function(หัวข้อคำถาม)
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Status
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Employed
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Employed
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Employed
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Employed
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Employed
              </th>
              <th class="text-secondary opacity-7"></th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="q in questions" :key="q.id">
              <td>
                <div class="d-flex px-2 py-1">
                  <div>
                    <img src="../../assets/img/team-2.jpg" class="avatar avatar-sm me-3" alt="user1" />
                  </div>
                  <div class="d-flex flex-column justify-content-center">
                    <h6 class="mb-0 text-sm"> {{ q.question_Type }}</h6>
                    <p class="text-xs text-secondary mb-0">

                    </p>
                  </div>
                </div>
              </td>
              <td>
                <!-- <p class="text-xs font-weight-bold mb-0">Manager</p> -->
                <p class="text-xs text-secondary mb-0">{{ q.question_Title }}</p>
              </td>
              <td class="align-middle text-center text-sm">
                <span class="badge badge-sm bg-gradient-success">Online</span>
              </td>
              <td class="align-middle text-center">
                <span class="text-secondary text-xs font-weight-bold">23/04/18</span>
              </td>
              <td class="align-middle text-center">
                <a href="javascript:;" class="text-secondary font-weight-bold text-xs" data-toggle="tooltip"
                  data-original-title="Edit user">Edit</a>
              </td>
              <td class="align-middle text-center">
                <a href="javascript:;" class="text-secondary font-weight-bold text-xs" data-toggle="tooltip"
                  data-original-title="Edit user">Edit</a>
              </td>
              <td class="align-middle text-center">
                <b-button variant="warning">Edit</b-button>
              </td>
              <td class="align-middle text-center">
                <b-button variant="danger">Delete</b-button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios';
import ArgonButton from '@/components/ArgonButton.vue'
import FormModal from '@/views/components/Modal.vue'
import { BButton } from 'bootstrap-vue-next'
//import api from '@/services/api'

export default {
  name: 'QuestionsTable',
  components: {
    ArgonButton,
    BButton,
    FormModal
  },
  data() {
    return {
      questions: [],
      showModal: false,
      isLoading: false
    };
  },
  mounted() {
    this.fetchQuestions();
  },
  methods: {
    async fetchQuestions() {
      this.isLoading = true
      try {
        const res = await axios.get('https://peppy-tiramisu-91f4be.netlify.app/api/questions');
        this.questions = res.data;
        console.log(res.data);
      } catch (error) {
        console.error('Error fetching questions:', error);
      } finally {
        this.isLoading = false  // ← จบการโหลด
      }
    },
    handleModalDone() {
      this.showModal = false
      this.fetchQuestions()
    },
  },
};
</script>