<template>
  <div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel"
    aria-hidden="true">
    <div class="modal-dialog" role="document">
      <div class="modal-content">
        <div class="modal-header">
          <h4 class="modal-title" id="exampleModalLabel">ส่งคำถามถึงโรงงานน้ำตาล</h4>
          <button type="button" class="close" data-dismiss="modal" aria-label="Close">
            <span aria-hidden="true">&times;</span>
          </button>
        </div>
        <form @submit.prevent="submitForm">
          <div class="modal-body">
            <!-- <input v-model="formData.name" placeholder="ชื่อ" required />
            <input v-model="formData.email" placeholder="อีเมล" required /> -->
            <div class="mb-3">
              <label>ประเภทคำถาม</label>
              <select class="form-select" v-model="formData.question_type" required>
                <option disabled value>- กรุณาเลือกประเภทคำถาม -</option>
                <option value="สมัครงาน">สมัครงาน</option>
                <option value="คุณภาพ/มาตรฐาน">คุณภาพ/มาตรฐาน</option>
                <option value="ข้อมูลทั่วไป">ข้อมูลทั่วไป</option>
                <option value="อื่นๆ">อื่นๆ</option>
              </select>
            </div>
            <div class="mb-3">
              <label for="exampleFormControlInput1" class="form-label">หัวข้อคำถาม</label>
              <input v-model="formData.question_title" type="text" class="form-control" id="exampleFormControlInput1"
                placeholder="" required>
            </div>
            <div class="mb-3">
              <label for="exampleFormControlTextarea1" class="form-label">รายละเอียดคำถาม</label>
              <textarea v-model="formData.question_detail" class="form-control"
                id="exampleFormControlTextarea1"></textarea>
            </div>
            <div class="mb-3">
              <label>ชื่อผู้สอบถาม</label>
              <input v-model="formData.user_Name" type="text" class="form-control" id="exampleFormControlInput1"
                placeholder="" required>
            </div>
            <div class="mb-3">
              <label>อีเมล/เบอร์โทร (ไม่บังคับ)</label>
              <input v-model="formData.user_contact" type="text" class="form-control" id="exampleFormControlInput1"
                placeholder="">
            </div>
            <div class="mb-3">
              <label>ช่องทาง/แหล่งที่มา</label>
              <select class="form-select" v-model="formData.source_channel" required>
                <option disabled value>- ช่องทาง/แหล่งที่มา -</option>
                <option value="Web">Web</option>
                <option value="Facebook">Facebook</option>
                <option value="Tiktok">Tiktok</option>
                <option value="Instagram">Instagram</option>
                <option value="Line">Line</option>
              </select>
            </div>
          </div>
          <div class="modal-footer">
            <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
            <button type="submit" class="btn btn-primary">Save changes</button>
          </div>
        </form>
        <p v-if="status">{{ status }}</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
label {
  display: block;
  text-align: left;
}
</style>

<script>
import axios from 'axios';
//import api from '@/services/api';

export default {
  data() {
    return {
      formData: {
        question_type: '',
        question_title: '',
        question_detail: '',
        user_name: '',
        user_contact: '',
        source_channel: '',
        status: 'new'
      }
    }
  },
  methods: {
    async submitForm() {
      try {
        await axios.post('https://peppy-tiramisu-91f4be.netlify.app/api/Questions', this.formData,
          {
            headers: {
              'Content-Type': 'application/json'
            }
          });
        alert('บันทึกข้อมูลแล้ว!')
      } catch (error) {
        console.error(error)
        alert('เกิดข้อผิดพลาด')
      }
    }
  }
}
</script>
