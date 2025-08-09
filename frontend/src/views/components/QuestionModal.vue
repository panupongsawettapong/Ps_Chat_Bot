<template>
  <div class="modal-backdrop" v-if="visible">
    <div class="modal d-block" tabindex="-1">
      <div class="modal-dialog" role="document">
        <div class="modal-content">
          <div class="modal-header">
            <h4 class="modal-title" id="exampleModalLabel">ส่งคำถามถึงโรงงานน้ำตาล</h4>
            <button type="button" class="close" @click="closeModal">
              <span aria-hidden="true">&times;</span>
            </button>
          </div>
          <form @submit.prevent="submitForm">
            <div class="modal-body">
              <!-- <input v-model="formData.name" placeholder="ชื่อ" required />
            <input v-model="formData.email" placeholder="อีเมล" required /> -->
              <div class="mb-3">
                <label>ประเภทคำถาม</label>
                <select class="form-select" v-model="formData.question_Type" required>
                  <option disabled value>- กรุณาเลือกประเภทคำถาม -</option>
                  <option v-for="cat in categoriesAll" :key="cat.id" :value="cat.id">
                    {{ cat.name }}
                  </option>
                </select>

                <!--  <select class="form-select" v-model="formData.question_Type" required>
                  <option disabled value>- กรุณาเลือกประเภทคำถาม -</option>
                  <option value="สมัครงาน">สมัครงาน</option>
                  <option value="คุณภาพ/มาตรฐาน">คุณภาพ/มาตรฐาน</option>
                  <option value="ข้อมูลทั่วไป">ข้อมูลทั่วไป</option>
                  <option value="อื่นๆ">อื่นๆ</option>
                </select> -->
              </div>
              <div class="mb-3">
                <label for="exampleFormControlInput1" class="form-label">หัวข้อคำถาม</label>
                <input v-model="formData.question_Title" type="text" class="form-control" id="exampleFormControlInput1"
                  placeholder="" required>
              </div>
              <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">รายละเอียดคำถาม</label>
                <textarea v-model="formData.question_Detail" class="form-control"
                  id="exampleFormControlTextarea1"></textarea>
              </div>
              <div class="mb-3">
                <label>ชื่อผู้สอบถาม</label>
                <input v-model="formData.user_Name" type="text" class="form-control" id="exampleFormControlInput1"
                  placeholder="" required>
              </div>
              <div class="mb-3">
                <label>อีเมล/เบอร์โทร (ไม่บังคับ)</label>
                <input v-model="formData.user_Contact" type="text" class="form-control" id="exampleFormControlInput1"
                  placeholder="">
              </div>
              <div class="mb-3">
                <label>ความเร่งด่วน</label>
                <select class="form-select" v-model="formData.priority" required>
                  <option disabled value>- กรุณาเลือกความเร่งด่วน -</option>
                  <option value="Low">Low</option>
                  <option value="Medium">Medium</option>
                  <option value="High">High</option>
                </select>
              </div>
              <div class="mb-3">
                <label>ช่องทาง/แหล่งที่มา</label>
                <select class="form-select" v-model="formData.source_Channel" required>
                  <option disabled value>- กรุณาเลือกช่องทาง/แหล่งที่มา -</option>
                  <option value="Web">Web</option>
                  <option value="Facebook">Facebook</option>
                  <option value="Tiktok">Tiktok</option>
                  <option value="Instagram">Instagram</option>
                  <option value="Line">Line</option>
                </select>
              </div>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" @click="closeModal">Close</button>
              <button type="submit" class="btn btn-primary">Save changes</button>
            </div>
          </form>
          <p v-if="status">{{ status }}</p>
        </div>
      </div>
    </div>
  </div>
</template>


<script>
import axios from 'axios'

export default {
  props: ['visible', 'editId'],
  emits: ['done'],
  data() {
    return {
      formData: {
        question_Type: '',
        question_Title: '',
        question_Detail: '',
        user_Name: '',
        user_Contact: '',
        priority: '',
        source_Channel: '',
        status: 'new'
      }
    }
  },
  watch: {
    // ดึงข้อมูลจาก backend เมื่อ editId เปลี่ยน
    editId: {
      immediate: true,
      handler(newId) {
        if (newId) {
          this.loadData(newId)
        } else {
          this.resetForm()
        }
      }
    }
  },
  mounted() {
    this.fetchCategory();
  },
  methods: {
    async loadData(id) {
      try {
        const res = await axios.get(`https://localhost:5275/api/Questions/${id}`)
        this.formData = res.data
      } catch (err) {
        console.error('โหลดข้อมูลผิดพลาด:', err)
        alert('ไม่สามารถโหลดข้อมูลได้')
      }
    },
    resetForm() {
      this.formData = {
        question_Type: '',
        question_Title: '',
        question_Detail: '',
        user_Name: '',
        user_Contact: '',
        priority: '',
        source_Channel: '',
        status: 'new'
      }
    },
    async submitForm() {
      try {
        if (this.editId) {
          // แก้ไขข้อมูล
          await axios.put(`https://localhost:5275/api/Questions/${this.editId}`, this.formData)
          alert('แก้ไขข้อมูลเรียบร้อย')
        } else {
          // เพิ่มข้อมูลใหม่
          await axios.post('https://localhost:5275/api/Questions', this.formData)
          alert('บันทึกข้อมูลใหม่เรียบร้อย')
        }

        this.$emit('done') // ปิด modal
      } catch (error) {
        console.error('เกิดข้อผิดพลาดในการบันทึก:', error)
        alert('เกิดข้อผิดพลาดในการบันทึกข้อมูล')
      }
    },
    async fetchCategory() {
      try {
        const res = await axios.get('https://peppy-tiramisu-91f4be.netlify.app/api/category');
        this.categoriesAll = res.data;
      } catch (error) {
        console.error('Error fetching categories:', error);
      }
    },
    closeModal() {
      this.$emit('done')
    }
  }
}
</script>


<style scoped>
.modal-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 1050;
}

label {
  display: block;
  text-align: left;
}
</style>
